using AutoMapper;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;

namespace FixIt.Api.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITicketHubService _ticketHubService;
    private readonly INotificationService _notificationService;
    private readonly IMapper _mapper;
    private readonly ILogger<TicketService> _logger;

    public TicketService(
        ITicketRepository ticketRepository,
        IUserRepository userRepository,
        ITicketHubService ticketHubService,
        INotificationService notificationService,
        IMapper mapper,
        ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _userRepository = userRepository;
        _ticketHubService = ticketHubService;
        _notificationService = notificationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TicketResponseDto> CreateTicketAsync(
        CreateTicketRequestDto request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var category = await _ticketRepository.GetCategoryByIdAsync(request.CategoryId, cancellationToken);
        if (category == null)
        {
            throw new ArgumentException("Invalid category.");
        }

        var priority = TicketStatusHelper.ParsePriority(request.Priority);
        var slaRule = await _ticketRepository.GetSlaRuleByPriorityAsync(priority, cancellationToken);
        var hoursToResolve = slaRule?.HoursToResolve ?? 48;

        var now = DateTime.UtcNow;
        var ticketNumber = await GenerateTicketNumberAsync(now, cancellationToken);

        var ticket = new Ticket
        {
            TicketNumber = ticketNumber,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Priority = priority,
            Status = TicketStatus.Open,
            CategoryId = request.CategoryId,
            CreatedByUserId = userId,
            CreatedAt = now,
            UpdatedAt = now,
            DueDate = now.AddHours(hoursToResolve)
        };

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _ticketRepository.SaveChangesAsync(cancellationToken);

        await _ticketRepository.AddAuditLogAsync(new AuditLog
        {
            TicketId = ticket.TicketId,
            NewStatus = TicketStatus.Open,
            Action = "Created",
            Details = $"Ticket {ticketNumber} created with {priority} priority.",
            ChangedBy = userId,
            ChangedAt = now
        }, cancellationToken);

        await _ticketRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Ticket created: {TicketNumber} by {UserId}", ticketNumber, userId);

        var created = await _ticketRepository.GetByIdAsync(ticket.TicketId, cancellationToken: cancellationToken);
        return MapToResponse(created!);
    }

    public async Task<TicketDetailResponseDto> GetTicketByIdAsync(
        int ticketId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, includeAuditLogs: true, cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanView(ticket, userId, roles);

        var dto = _mapper.Map<TicketDetailResponseDto>(ticket);
        dto.AuditHistory = ticket.AuditLogs
            .OrderByDescending(a => a.ChangedAt)
            .Select(a => _mapper.Map<AuditLogResponseDto>(a))
            .ToList();

        return dto;
    }

    public async Task<PagedResult<TicketResponseDto>> GetTicketsAsync(
        TicketFilterDto filter,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var scope = BuildAccessScope(userId, roles);
        var paged = await _ticketRepository.GetPagedAsync(filter, scope, cancellationToken);

        return new PagedResult<TicketResponseDto>
        {
            Items = paged.Items.Select(MapToResponse).ToList(),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<TicketResponseDto> UpdateStatusAsync(
        int ticketId,
        UpdateTicketStatusRequestDto request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetTicketForUpdateAsync(ticketId, cancellationToken);
        var newStatus = TicketStatusHelper.ParseStatus(request.Status);
        var oldStatus = ticket.Status;

        if (oldStatus == TicketStatus.Closed)
        {
            throw new InvalidOperationException("Closed tickets cannot be updated.");
        }

        if (newStatus == TicketStatus.Closed)
        {
            throw new InvalidOperationException("Use the close endpoint to close a ticket.");
        }

        if (!TicketStatusHelper.CanTransition(oldStatus, newStatus))
        {
            throw new InvalidOperationException(
                $"Cannot transition from {TicketStatusHelper.ToDisplayString(oldStatus)} to {TicketStatusHelper.ToDisplayString(newStatus)}.");
        }

        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;

        if (newStatus == TicketStatus.Resolved)
        {
            ticket.ResolvedAt = DateTime.UtcNow;
        }
        else if (oldStatus == TicketStatus.Resolved && newStatus == TicketStatus.InProgress)
        {
            ticket.ResolvedAt = null;
        }

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        await _ticketRepository.AddAuditLogAsync(new AuditLog
        {
            TicketId = ticket.TicketId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Action = "StatusChanged",
            Details = $"Status changed from {TicketStatusHelper.ToDisplayString(oldStatus)} to {TicketStatusHelper.ToDisplayString(newStatus)}.",
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        }, cancellationToken);

        await _ticketRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Ticket {TicketId} status updated to {Status} by {UserId}", ticketId, newStatus, userId);

        var updated = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        var response = MapToResponse(updated!);

        await _ticketHubService.BroadcastStatusUpdateAsync(ticketId, response, cancellationToken);

        var notifyType = newStatus == TicketStatus.Resolved
            ? NotificationTypes.TicketResolved
            : NotificationTypes.StatusUpdated;

        var notifyMessage = newStatus == TicketStatus.Resolved
            ? $"Ticket {updated!.TicketNumber} has been resolved."
            : $"Ticket {updated!.TicketNumber} status changed to {TicketStatusHelper.ToDisplayString(newStatus)}.";

        var recipients = new List<string> { updated.CreatedByUserId };
        if (!string.IsNullOrEmpty(updated.AssignedToUserId))
        {
            recipients.Add(updated.AssignedToUserId);
        }

        await _notificationService.NotifyMultipleAsync(recipients, notifyMessage, notifyType, ticketId, userId, cancellationToken);

        return response;
    }

    public async Task<TicketResponseDto> AssignTicketAsync(
        int ticketId,
        AssignTicketRequestDto request,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        if (!roles.Contains(AppRoles.Agent) && !roles.Contains(AppRoles.Supervisor))
        {
            throw new UnauthorizedAccessException("Only agents and supervisors can assign tickets.");
        }

        var ticket = await GetTicketForUpdateAsync(ticketId, cancellationToken);

        if (ticket.Status == TicketStatus.Closed)
        {
            throw new InvalidOperationException("Closed tickets cannot be assigned.");
        }

        var assignee = await _userRepository.GetByIdAsync(request.AssignedToUserId, cancellationToken);
        if (assignee == null || !assignee.IsActive)
        {
            throw new ArgumentException("Invalid assignee.");
        }

        var assigneeRoles = await _userRepository.GetRolesAsync(assignee, cancellationToken);
        if (!assigneeRoles.Contains(AppRoles.Agent) && !assigneeRoles.Contains(AppRoles.Supervisor))
        {
            throw new ArgumentException("Tickets can only be assigned to agents or supervisors.");
        }

        if (roles.Contains(AppRoles.Agent) && !roles.Contains(AppRoles.Supervisor)
            && request.AssignedToUserId != userId)
        {
            throw new UnauthorizedAccessException("Agents can only assign tickets to themselves.");
        }

        var previousAssignee = ticket.AssignedToUserId;
        ticket.AssignedToUserId = request.AssignedToUserId;
        ticket.UpdatedAt = DateTime.UtcNow;

        if (ticket.Status == TicketStatus.Open)
        {
            ticket.Status = TicketStatus.InProgress;
        }

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        await _ticketRepository.AddAuditLogAsync(new AuditLog
        {
            TicketId = ticket.TicketId,
            OldStatus = previousAssignee == null ? TicketStatus.Open : null,
            NewStatus = ticket.Status == TicketStatus.InProgress ? TicketStatus.InProgress : null,
            Action = "Assigned",
            Details = $"Ticket assigned to {assignee.FullName}.",
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        }, cancellationToken);

        await _ticketRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Ticket {TicketId} assigned to {AssigneeId}", ticketId, request.AssignedToUserId);

        var updated = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        var response = MapToResponse(updated!);

        await _ticketHubService.BroadcastAssignmentAsync(ticketId, response, cancellationToken);
        await _ticketHubService.BroadcastStatusUpdateAsync(ticketId, response, cancellationToken);

        await _notificationService.CreateAndNotifyAsync(
            request.AssignedToUserId,
            $"Ticket {updated!.TicketNumber} has been assigned to you.",
            NotificationTypes.TicketAssigned,
            ticketId,
            cancellationToken);

        if (updated.CreatedByUserId != userId)
        {
            await _notificationService.CreateAndNotifyAsync(
                updated.CreatedByUserId,
                $"Ticket {updated.TicketNumber} assigned to {assignee.FullName}.",
                NotificationTypes.TicketAssigned,
                ticketId,
                cancellationToken);
        }

        return response;
    }

    public async Task<TicketResponseDto> CloseTicketAsync(
        int ticketId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetTicketForUpdateAsync(ticketId, cancellationToken);

        if (ticket.Status != TicketStatus.Resolved)
        {
            throw new InvalidOperationException("Only resolved tickets can be closed.");
        }

        var oldStatus = ticket.Status;
        ticket.Status = TicketStatus.Closed;
        ticket.ClosedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);
        await _ticketRepository.AddAuditLogAsync(new AuditLog
        {
            TicketId = ticket.TicketId,
            OldStatus = oldStatus,
            NewStatus = TicketStatus.Closed,
            Action = "Closed",
            Details = "Ticket closed.",
            ChangedBy = userId,
            ChangedAt = DateTime.UtcNow
        }, cancellationToken);

        await _ticketRepository.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Ticket {TicketId} closed by {UserId}", ticketId, userId);

        var updated = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        var response = MapToResponse(updated!);

        await _ticketHubService.BroadcastStatusUpdateAsync(ticketId, response, cancellationToken);

        await _notificationService.CreateAndNotifyAsync(
            updated!.CreatedByUserId,
            $"Ticket {updated.TicketNumber} has been closed.",
            NotificationTypes.StatusUpdated,
            ticketId,
            cancellationToken);

        return response;
    }

    public async Task<IList<AuditLogResponseDto>> GetAuditHistoryAsync(
        int ticketId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, includeAuditLogs: true, cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanView(ticket, userId, roles);

        return ticket.AuditLogs
            .OrderByDescending(a => a.ChangedAt)
            .Select(a => _mapper.Map<AuditLogResponseDto>(a))
            .ToList();
    }

    public async Task<IList<TicketResponseDto>> GetBreachedTicketsAsync(
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        if (!roles.Contains(AppRoles.Agent) && !roles.Contains(AppRoles.Supervisor))
        {
            throw new UnauthorizedAccessException("Only agents and supervisors can view breached tickets.");
        }

        var tickets = await _ticketRepository.GetEscalatedTicketsAsync(cancellationToken);
        return tickets.Select(MapToResponse).ToList();
    }

    private async Task<Ticket> GetTicketForUpdateAsync(int ticketId, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }
        return ticket;
    }

    private static TicketAccessScope BuildAccessScope(string userId, IList<string> roles) =>
        new() { UserId = userId, Roles = roles };

    private static void EnsureCanView(Ticket ticket, string userId, IList<string> roles)
    {
        var isEmployeeOnly = roles.Contains(AppRoles.Employee) &&
                             !roles.Contains(AppRoles.Agent) &&
                             !roles.Contains(AppRoles.Supervisor);

        if (isEmployeeOnly && ticket.CreatedByUserId != userId)
        {
            throw new UnauthorizedAccessException("You do not have access to this ticket.");
        }
    }

    private async Task<string> GenerateTicketNumberAsync(DateTime date, CancellationToken cancellationToken)
    {
        var count = await _ticketRepository.GetDailyTicketCountAsync(date, cancellationToken);
        return $"FIX-{date:yyyyMMdd}-{(count + 1):D4}";
    }

    private TicketResponseDto MapToResponse(Ticket ticket)
    {
        var dto = _mapper.Map<TicketResponseDto>(ticket);
        dto.Priority = ticket.Priority.ToString();
        dto.Status = TicketStatusHelper.ToDisplayString(ticket.Status);
        dto.CategoryName = ticket.Category?.CategoryName ?? string.Empty;
        dto.CreatedByName = ticket.CreatedByUser?.FullName ?? string.Empty;
        dto.AssignedToName = ticket.AssignedToUser?.FullName;
        return dto;
    }
}

using AutoMapper;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Entities;
using FixIt.Api.Entities.Enums;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;

namespace FixIt.Api.Services;

public class SLAService : ISLAService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationService _notificationService;
    private readonly ITicketHubService _ticketHubService;
    private readonly IMapper _mapper;
    private readonly ILogger<SLAService> _logger;

    public SLAService(
        ITicketRepository ticketRepository,
        IUserRepository userRepository,
        INotificationService notificationService,
        ITicketHubService ticketHubService,
        IMapper mapper,
        ILogger<SLAService> logger)
    {
        _ticketRepository = ticketRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _ticketHubService = ticketHubService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<int> ProcessSlaBreachesAsync(CancellationToken cancellationToken = default)
    {
        var breachedTickets = await _ticketRepository.GetTicketsDueForEscalationAsync(cancellationToken);

        if (breachedTickets.Count == 0)
        {
            _logger.LogDebug("SLA check completed — no breaches found.");
            return 0;
        }

        _logger.LogInformation("SLA check found {Count} breached ticket(s) to escalate.", breachedTickets.Count);

        foreach (var ticket in breachedTickets)
        {
            await EscalateTicketAsync(ticket, cancellationToken);
        }

        return breachedTickets.Count;
    }

    public async Task EscalateTicketAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        if (ticket.Escalated)
        {
            return;
        }

        var now = DateTime.UtcNow;
        ticket.Escalated = true;
        ticket.EscalatedAt = now;
        ticket.UpdatedAt = now;

        await _ticketRepository.UpdateAsync(ticket, cancellationToken);

        var systemUser = await _userRepository.GetByEmailAsync(AppUsers.SystemEmail, cancellationToken);
        var changedBy = systemUser?.Id ?? ticket.CreatedByUserId;

        await _ticketRepository.AddAuditLogAsync(new AuditLog
        {
            TicketId = ticket.TicketId,
            Action = "SlaEscalated",
            Details = $"SLA breached. Due date was {ticket.DueDate:u}. Ticket escalated to supervisor.",
            ChangedBy = changedBy,
            ChangedAt = now
        }, cancellationToken);

        await _ticketRepository.SaveChangesAsync(cancellationToken);

        var response = MapToResponse(ticket);
        await _ticketHubService.BroadcastSlaEscalationAsync(ticket.TicketId, response, cancellationToken);
        await _ticketHubService.BroadcastStatusUpdateAsync(ticket.TicketId, response, cancellationToken);

        var supervisors = await _userRepository.GetUsersInRoleAsync(AppRoles.Supervisor, cancellationToken);
        var message = $"SLA breached: Ticket {ticket.TicketNumber} ({ticket.Title}) requires attention.";

        foreach (var supervisor in supervisors)
        {
            await _notificationService.CreateAndNotifyAsync(
                supervisor.Id,
                message,
                NotificationTypes.SlaBreached,
                ticket.TicketId,
                cancellationToken);
        }

        if (!string.IsNullOrEmpty(ticket.AssignedToUserId))
        {
            await _notificationService.CreateAndNotifyAsync(
                ticket.AssignedToUserId,
                $"SLA breached on assigned ticket {ticket.TicketNumber}.",
                NotificationTypes.SlaBreached,
                ticket.TicketId,
                cancellationToken);
        }

        _logger.LogWarning("Ticket {TicketNumber} escalated due to SLA breach.", ticket.TicketNumber);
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

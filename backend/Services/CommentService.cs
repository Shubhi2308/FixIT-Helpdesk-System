using AutoMapper;
using FixIt.Api.DTOs.Comments;
using FixIt.Api.Entities;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;

namespace FixIt.Api.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly ITicketHubService _ticketHubService;
    private readonly INotificationService _notificationService;
    private readonly IMapper _mapper;
    private readonly ILogger<CommentService> _logger;

    public CommentService(
        ICommentRepository commentRepository,
        ITicketRepository ticketRepository,
        ITicketHubService ticketHubService,
        INotificationService notificationService,
        IMapper mapper,
        ILogger<CommentService> logger)
    {
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
        _ticketHubService = ticketHubService;
        _notificationService = notificationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CommentResponseDto> AddCommentAsync(
        CreateCommentRequestDto request,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(request.TicketId, cancellationToken: cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanView(ticket, userId, roles);

        if (request.IsInternal && !roles.Contains(AppRoles.Agent) && !roles.Contains(AppRoles.Supervisor))
        {
            throw new UnauthorizedAccessException("Only agents can post internal comments.");
        }

        if (ticket.Status == Entities.Enums.TicketStatus.Closed)
        {
            throw new InvalidOperationException("Cannot comment on a closed ticket.");
        }

        var comment = new Comment
        {
            TicketId = request.TicketId,
            UserId = userId,
            Message = request.Message.Trim(),
            IsInternal = request.IsInternal,
            CreatedAt = DateTime.UtcNow
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
        await _commentRepository.SaveChangesAsync(cancellationToken);

        var saved = await _commentRepository.GetByIdAsync(comment.CommentId, cancellationToken);
        var dto = MapToResponse(saved!);

        await _ticketHubService.BroadcastCommentAsync(request.TicketId, dto, cancellationToken);

        var recipients = new List<string> { ticket.CreatedByUserId };
        if (!string.IsNullOrEmpty(ticket.AssignedToUserId))
        {
            recipients.Add(ticket.AssignedToUserId);
        }

        await _notificationService.NotifyMultipleAsync(
            recipients,
            $"New comment on ticket {ticket.TicketNumber}",
            NotificationTypes.NewComment,
            ticket.TicketId,
            userId,
            cancellationToken);

        _logger.LogInformation("Comment added to ticket {TicketId} by {UserId}", request.TicketId, userId);
        return dto;
    }

    public async Task<IList<CommentResponseDto>> GetCommentsAsync(
        int ticketId,
        string userId,
        IList<string> roles,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId, cancellationToken: cancellationToken);
        if (ticket == null)
        {
            throw new KeyNotFoundException("Ticket not found.");
        }

        EnsureCanView(ticket, userId, roles);

        var isAgent = roles.Contains(AppRoles.Agent) || roles.Contains(AppRoles.Supervisor);
        var comments = await _commentRepository.GetByTicketIdAsync(ticketId, isAgent, cancellationToken);

        return comments.Select(MapToResponse).ToList();
    }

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

    private CommentResponseDto MapToResponse(Comment comment)
    {
        var dto = _mapper.Map<CommentResponseDto>(comment);
        dto.UserName = comment.User?.FullName ?? string.Empty;
        return dto;
    }
}

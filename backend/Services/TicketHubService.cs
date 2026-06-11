using FixIt.Api.DTOs.Comments;
using FixIt.Api.DTOs.Notifications;
using FixIt.Api.DTOs.Tickets;
using FixIt.Api.Helpers;
using FixIt.Api.Interfaces;
using FixIt.Api.SignalR;
using Microsoft.AspNetCore.SignalR;

namespace FixIt.Api.Services;

public class TicketHubService : ITicketHubService
{
    private readonly IHubContext<TicketHub> _hubContext;
    private readonly ILogger<TicketHubService> _logger;

    public TicketHubService(IHubContext<TicketHub> hubContext, ILogger<TicketHubService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task BroadcastCommentAsync(int ticketId, CommentResponseDto comment, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group(HubGroups.TicketGroup(ticketId))
            .SendAsync(HubEvents.ReceiveComment, comment, cancellationToken);

        _logger.LogDebug("Broadcast comment {CommentId} to ticket group {TicketId}", comment.CommentId, ticketId);
    }

    public async Task BroadcastStatusUpdateAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group(HubGroups.TicketGroup(ticketId))
            .SendAsync(HubEvents.ReceiveStatusUpdate, ticket, cancellationToken);

        _logger.LogDebug("Broadcast status update for ticket {TicketId}", ticketId);
    }

    public async Task BroadcastAssignmentAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group(HubGroups.TicketGroup(ticketId))
            .SendAsync(HubEvents.ReceiveAssignment, ticket, cancellationToken);

        _logger.LogDebug("Broadcast assignment for ticket {TicketId}", ticketId);
    }

    public async Task BroadcastSlaEscalationAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group(HubGroups.TicketGroup(ticketId))
            .SendAsync(HubEvents.ReceiveSlaEscalation, ticket, cancellationToken);

        _logger.LogDebug("Broadcast SLA escalation for ticket {TicketId}", ticketId);
    }

    public async Task SendNotificationAsync(string userId, NotificationResponseDto notification, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .User(userId)
            .SendAsync(HubEvents.ReceiveNotification, notification, cancellationToken);

        _logger.LogDebug("Sent notification {NotificationId} to user {UserId}", notification.NotificationId, userId);
    }
}

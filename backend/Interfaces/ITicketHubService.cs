using FixIt.Api.DTOs.Comments;
using FixIt.Api.DTOs.Notifications;
using FixIt.Api.DTOs.Tickets;

namespace FixIt.Api.Interfaces;

public interface ITicketHubService
{
    Task BroadcastCommentAsync(int ticketId, CommentResponseDto comment, CancellationToken cancellationToken = default);
    Task BroadcastStatusUpdateAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default);
    Task BroadcastAssignmentAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default);
    Task BroadcastSlaEscalationAsync(int ticketId, TicketResponseDto ticket, CancellationToken cancellationToken = default);
    Task SendNotificationAsync(string userId, NotificationResponseDto notification, CancellationToken cancellationToken = default);
}

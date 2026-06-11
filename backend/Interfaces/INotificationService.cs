using FixIt.Api.DTOs.Notifications;

namespace FixIt.Api.Interfaces;

public interface INotificationService
{
    Task<NotificationResponseDto> CreateAndNotifyAsync(string userId, string message, string type, int? ticketId, CancellationToken cancellationToken = default);
    Task NotifyMultipleAsync(IEnumerable<string> userIds, string message, string type, int? ticketId, string excludeUserId, CancellationToken cancellationToken = default);
    Task<IList<NotificationResponseDto>> GetNotificationsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(int notificationId, string userId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default);
}

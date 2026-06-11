using AutoMapper;
using FixIt.Api.DTOs.Notifications;
using FixIt.Api.Entities;
using FixIt.Api.Interfaces;

namespace FixIt.Api.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly ITicketHubService _ticketHubService;
    private readonly IMapper _mapper;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        INotificationRepository notificationRepository,
        ITicketHubService ticketHubService,
        IMapper mapper,
        ILogger<NotificationService> logger)
    {
        _notificationRepository = notificationRepository;
        _ticketHubService = ticketHubService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<NotificationResponseDto> CreateAndNotifyAsync(
        string userId,
        string message,
        string type,
        int? ticketId,
        CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = userId,
            Message = message,
            Type = type,
            TicketId = ticketId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<NotificationResponseDto>(notification);
        await _ticketHubService.SendNotificationAsync(userId, dto, cancellationToken);

        _logger.LogDebug("Notification created for user {UserId}: {Type}", userId, type);
        return dto;
    }

    public async Task NotifyMultipleAsync(
        IEnumerable<string> userIds,
        string message,
        string type,
        int? ticketId,
        string excludeUserId,
        CancellationToken cancellationToken = default)
    {
        var recipients = userIds
            .Where(id => id != excludeUserId)
            .Distinct()
            .ToList();

        foreach (var userId in recipients)
        {
            await CreateAndNotifyAsync(userId, message, type, ticketId, cancellationToken);
        }
    }

    public async Task<IList<NotificationResponseDto>> GetNotificationsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var notifications = await _notificationRepository.GetByUserIdAsync(userId, cancellationToken: cancellationToken);
        return notifications.Select(n => _mapper.Map<NotificationResponseDto>(n)).ToList();
    }

    public Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default) =>
        _notificationRepository.GetUnreadCountAsync(userId, cancellationToken);

    public async Task MarkAsReadAsync(int notificationId, string userId, CancellationToken cancellationToken = default)
    {
        await _notificationRepository.MarkAsReadAsync(notificationId, userId, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        await _notificationRepository.MarkAllAsReadAsync(userId, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }
}

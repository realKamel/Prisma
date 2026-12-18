using Prisma.Application.Features.Notifications.DTOs;

namespace Prisma.Application.Abstractions.Notification;

/// <summary>
/// Strongly typed SignalR client contract. Implemented by the presentation layer hub.
/// </summary>
public interface INotificationHubClient
{
    Task NotificationsReceived(
        IReadOnlyCollection<NotificationDto> notifications,
        CancellationToken cancellationToken = default
    );
}

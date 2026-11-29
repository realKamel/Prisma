using Prisma.Application.Features.Notifications.DTOs;

namespace Prisma.Application.Abstractions.Notification;

/// <summary>
/// Transport-agnostic bridge used by application event handlers to broadcast
/// chat updates without depending on SignalR.
/// </summary>
public interface INotificationHubService
{
    Task SendNotificationsAsync(
        Guid userId,
        IReadOnlyCollection<NotificationDto> notifications,
        CancellationToken cancellationToken = default
    );
}

using Microsoft.AspNetCore.SignalR;
using Prisma.Application.Abstractions.Notification;
using Prisma.Application.Features.Notifications.DTOs;

namespace Prisma.Infrastructure.Notifications;

/// <summary>
/// SignalR bridge. Generic over the concrete hub type so the hub itself stays in the
/// presentation layer while this transport adapter remains in the infrastructure layer.
/// </summary>
public sealed class NotificationHubService<THub>(
    IHubContext<THub, INotificationHubClient> hubContext
) : INotificationHubService
    where THub : Hub<INotificationHubClient>
{
    public Task SendNotificationsAsync(
        Guid userId,
        IReadOnlyCollection<NotificationDto> notifications,
        CancellationToken cancellationToken = default
    )
    {
        return hubContext.Clients.Group($"user:{userId:N}").NotificationsReceived(notifications);
    }
}

using Microsoft.AspNetCore.SignalR;
using Prisma.Application.Abstractions.Notification;
using Prisma.Application.Features.Notifications.DTOs;

namespace Prisma.Infrastructure.Notifications;

/// <summary>
/// SignalR bridge. Generic over the concrete hub type so the hub itself stays in the
/// presentation layer while this transport adapter remains in the infrastructure layer.
/// </summary>
/// <remarks>
/// Delivery targets the SignalR user mapping rather than a hand-managed group:
/// <c>AppUserIdProvider</c> resolves a connection's user from the JWT <c>sub</c> claim, so
/// every socket that user has open receives the payload without the hub having to join a
/// group on connect.
/// </remarks>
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
        return hubContext
            .Clients.User(userId.ToString())
            .NotificationsReceived(notifications, cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Notification;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Application.Features.Notifications.EventHandlers;

public static class DeliverNotificationsEventHandler
{
    public static async Task Handle(
        DeliverNotificationsRequest message,
        IReadonlyAppDbContext readonlyAppDbContext,
        INotificationHubService notificationHub,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(readonlyAppDbContext);
        ArgumentNullException.ThrowIfNull(notificationHub);

        if (message.NotificationIds.Count == 0)
        {
            return;
        }

        var notifications = await readonlyAppDbContext
            .Entity<NotificationRecipient, Guid>()
            .Where(x => message.NotificationIds.Contains(x.NotificationId))
            .Select(x => new
            {
                x.RecipientId,
                Notification = new NotificationDto(
                    x.Notification.Id,
                    x.Notification.Type,
                    x.Notification.Title,
                    x.Notification.Message,
                    x.Notification.CreatedAt,
                    x.ReadAt
                ),
            })
            .ToListAsync(cancellationToken);

        var lookup = notifications.ToLookup(x => x.RecipientId);

        await Task.WhenAll(
            lookup.Select(group =>
                notificationHub.SendNotificationsAsync(
                    group.Key,
                    [.. group.Select(x => x.Notification)],
                    cancellationToken
                )
            )
        );
    }
}

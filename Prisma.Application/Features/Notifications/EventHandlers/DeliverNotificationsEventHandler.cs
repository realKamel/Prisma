using Prisma.Application.Abstractions.Notification;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Aggregates.NotificationAggregate.Specifications;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Notifications.EventHandlers;

public static class DeliverNotificationsEventHandler
{
    public static async Task Handle(
        DeliverNotifications message,
        IUnitOfWork unitOfWork,
        INotificationHubService notificationHub,
        CancellationToken ct
    )
    {
        var notificationsRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        var notifications = await notificationsRepository.ListAsync(
            new NotificationsByIdsSpec(message.NotificationIds),
            ct
        );

        foreach (var group in notifications.GroupBy(x => x.UserId))
        {
            var payload = group.Select(MapToNotificationDto).ToList();

            await notificationHub.SendNotificationsAsync(group.Key, payload, ct);
        }
    }

    private static NotificationDto MapToNotificationDto(Notification notification)
    {
        return new NotificationDto(
            notification.Id,
            notification.Type,
            notification.Title,
            notification.Message,
            notification.CreatedAt,
            notification.ReadAt
        );
    }
}

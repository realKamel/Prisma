using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Application.Features.Notifications.DTOs;

public sealed record NotificationDto(
    Guid Id,
    NotificationType Type,
    string Title,
    string Message,
    DateTimeOffset? CreatedAt,
    DateTimeOffset? ReadAt
);

internal static class NotificationMapperHelper
{
    public static NotificationDto ToNotificationDto(this NotificationRecipient recipient)
    {
        var notification = recipient.Notification;

        return new NotificationDto(
            Id: notification.Id,
            Type: notification.Type,
            Title: notification.Title,
            Message: notification.Message,
            CreatedAt: notification.CreatedAt,
            ReadAt: recipient.ReadAt
        );
    }
}

namespace Prisma.Application.Features.Notifications.DTOs;

public sealed record DeliverNotificationsRequest(HashSet<Guid> NotificationIds);

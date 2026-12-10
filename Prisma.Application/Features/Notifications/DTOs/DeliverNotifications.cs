namespace Prisma.Application.Features.Notifications.DTOs;

public sealed record DeliverNotificationsRequest(IReadOnlyList<Guid> NotificationIds);

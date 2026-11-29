namespace Prisma.Application.Features.Notifications.DTOs;

public sealed record DeliverNotifications(IReadOnlyCollection<Guid> NotificationIds);

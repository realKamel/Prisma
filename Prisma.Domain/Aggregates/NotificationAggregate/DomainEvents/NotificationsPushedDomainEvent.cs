using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.NotificationAggregate.DomainEvents;

public sealed record NotificationsPushedDomainEvent(IReadOnlyList<Guid> NotificationsIds)
    : BaseDomainEvent;

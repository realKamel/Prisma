using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.NotificationAggregate.DomainEvents;

public record NotificationsPushedDomainEvent(IReadOnlyList<Guid> NotificationsIds)
    : BaseDomainEvent;

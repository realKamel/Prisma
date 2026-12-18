using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.FileObjectAggregate.Events;

public sealed record FileMarkedAsAvailableDomainEvent(Guid FileId) : BaseDomainEvent;

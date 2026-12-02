using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.FileObjectAggregate.Events;

public sealed record FileObjectDeattached(Guid FileObjectIdToBeRemoved) : BaseDomainEvent;

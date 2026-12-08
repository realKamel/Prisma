using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.VideoLibraryAggregate.Events;

public sealed record VideoProcessingCompletedEvent(Guid VideoId, int? OwnerSectionId)
    : BaseDomainEvent;

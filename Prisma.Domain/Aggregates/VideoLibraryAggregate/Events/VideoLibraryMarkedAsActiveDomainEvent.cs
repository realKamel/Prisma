using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.VideoLibraryAggregate.Events;

public sealed record VideoLibraryMarkedAsActiveDomainEvent(int VidoLibraryId) : BaseDomainEvent;

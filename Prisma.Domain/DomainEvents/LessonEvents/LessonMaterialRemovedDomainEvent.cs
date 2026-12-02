using Prisma.Domain.Common;

namespace Prisma.Domain.DomainEvents.LessonEvents;

public sealed record LessonMaterialRemovedDomainEvent(Guid FileObjectId) : BaseDomainEvent;

using Prisma.Domain.Common;

namespace Prisma.Domain.DomainEvents.LessonEvents;

public sealed record LessonPublishingFailedDomainEvent(int LessonId) : BaseDomainEvent;

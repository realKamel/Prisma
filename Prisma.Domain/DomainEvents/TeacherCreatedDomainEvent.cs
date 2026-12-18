using Prisma.Domain.Common;

namespace Prisma.Domain.DomainEvents;

public sealed record TeacherCreatedDomainEvent(Guid TeacherId) : BaseDomainEvent;

using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.ChatAggregate.Events;

public sealed record MessageReadDomainEvent(
    Guid ConversationId,
    Guid UserId,
    Guid LastReadMessageId,
    DateTimeOffset ReadAt
) : BaseDomainEvent;

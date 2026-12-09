using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.ChatAggregate.Events;

public sealed record MessageSentDomainEvent(
    Guid ConversationId,
    Guid MessageId,
    Guid SenderId,
    string Content,
    DateTimeOffset SentAt
) : BaseDomainEvent;

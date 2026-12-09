using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.ChatAggregate;

public sealed class Message : BaseEntity<Guid>
{
    private Message() { }

    private Message(
        Guid id,
        Guid conversationId,
        Guid senderId,
        string content,
        DateTimeOffset sentAt,
        Guid? clientMessageId
    )
    {
        Id = id;
        ConversationId = conversationId;
        SenderId = senderId;
        Content = content;
        SentAt = sentAt;
        ClientMessageId = clientMessageId;
    }

    public Guid ConversationId { get; private set; }
    public Guid SenderId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTimeOffset SentAt { get; private set; }

    /// <summary>Client-generated idempotency key; null for rows written before it existed.</summary>
    public Guid? ClientMessageId { get; private set; }

    internal static Message Create(
        Guid conversationId,
        Guid senderId,
        string content,
        DateTimeOffset sentAt,
        Guid? clientMessageId = null
    ) => new(Guid.CreateVersion7(), conversationId, senderId, content, sentAt, clientMessageId);
}

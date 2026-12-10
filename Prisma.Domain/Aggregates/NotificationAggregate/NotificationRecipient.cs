using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.NotificationAggregate;

public sealed class NotificationRecipient : BaseEntity<Guid>
{
    public Guid NotificationId { get; private set; }
    public Notification Notification { get; private set; } = null!;

    public Guid RecipientId { get; private set; }

    public DateTimeOffset? ReadAt { get; private set; }

    private NotificationRecipient() { }

    internal static NotificationRecipient Create(Guid notificationId, Guid recipientId)
    {
        return new NotificationRecipient
        {
            Id = Guid.CreateVersion7(),
            NotificationId = notificationId,
            RecipientId = recipientId,
        };
    }

    public void MarkAsRead(DateTimeOffset readAt)
    {
        ReadAt ??= readAt;
    }
}

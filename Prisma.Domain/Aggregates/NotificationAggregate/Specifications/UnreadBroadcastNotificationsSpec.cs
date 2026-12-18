using Ardalis.Specification;

namespace Prisma.Domain.Aggregates.NotificationAggregate.Specifications;

public sealed class UnreadNotificationsOfRecipientSpec : Specification<NotificationRecipient>
{
    public UnreadNotificationsOfRecipientSpec(Guid recipientId)
    {
        Query
            .Where(x => x.RecipientId == recipientId && x.ReadAt == null)
            .OrderByDescending(x => x.Notification.CreatedAt);
    }
}

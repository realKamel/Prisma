using Ardalis.Specification;

namespace Prisma.Domain.Aggregates.NotificationAggregate.Specifications;

public class UnreadNotificationsOfUserSpec : Specification<Notification>
{
    public UnreadNotificationsOfUserSpec(Guid userId)
    {
        Query.Where(x => x.UserId == userId && x.ReadAt == null);
    }
}

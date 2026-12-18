using Ardalis.Specification;

namespace Prisma.Domain.Aggregates.NotificationAggregate.Specifications;

public sealed class NotificationsByIdsSpec : Specification<Notification>
{
    public NotificationsByIdsSpec(IReadOnlyCollection<Guid> guids)
    {
        Query.Where(x => guids.Contains(x.Id));
    }
}

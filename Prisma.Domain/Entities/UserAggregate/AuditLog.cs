using Prisma.Domain.Common;

namespace Prisma.Domain.Entities.UserAggregate;

public sealed class AuditLog : BaseEntity<long>
{
    public string UserEmail { get; set; }
    public string Action { get; set; }
    public string TableName { get; set; }
    public string EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
}

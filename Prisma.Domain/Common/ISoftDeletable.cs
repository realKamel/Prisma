namespace Prisma.Domain.Common;

public interface ISoftDeletable
{
    Guid? DeletedBy { get; set; }
    bool IsDeleted { get; set; }
}

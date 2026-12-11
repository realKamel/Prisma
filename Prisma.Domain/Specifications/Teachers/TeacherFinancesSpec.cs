using Ardalis.Specification;
using Prisma.Domain.Aggregates.PaymentAggregate;
using Prisma.Domain.Enums;

namespace Prisma.Domain.Specifications.Teachers;

public class TeacherFinancesSpec : Specification<Payment>
{
    public TeacherFinancesSpec()
    {
        Query.Where(p => p.Status == PaymentStatus.Completed).AsNoTracking();
    }
}

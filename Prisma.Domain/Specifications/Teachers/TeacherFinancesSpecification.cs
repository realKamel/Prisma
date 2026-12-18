using System.Linq.Expressions;
using Ardalis.Specification;
using Prisma.Domain.Aggregates.PaymentAggregate;
using Prisma.Domain.Enums;

namespace Prisma.Domain.Specifications.Teachers;

public class TeacherFinancesSpecification<TResult> : Specification<Payment, TResult>
{
    public TeacherFinancesSpecification(
        Guid teacherId,
        Expression<Func<Payment, TResult>> selector,
        int? skip = null,
        int? take = null
    )
    {
        Query
            .Where(p => p.Lesson != null && p.Lesson.TeacherId == teacherId)
            .Where(p => p.Status == PaymentStatus.Completed)
            .OrderByDescending(p => p.PaidAt)
            .AsNoTracking()
            .Select(selector);
        if (take is not null)
            Query.Skip(skip ?? 0).Take(take.Value);
    }
}

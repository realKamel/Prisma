using System.Linq.Expressions;
using Ardalis.Specification;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public class LessonWithProjectionSpec<TResult> : Specification<Lesson, TResult>
{
    public LessonWithProjectionSpec(int id, Expression<Func<Lesson, TResult>> projection)
    {
        Query
            .Where(l => l.Id == id)
            .AsNoTracking()
            .Select(projection);
    }
    public LessonWithProjectionSpec(Guid? teacherId, Expression<Func<Lesson, TResult>> projection)
    {
        Query
            .Where(l => l.TeacherId == teacherId)
            .AsNoTracking()
            .Select(projection);
    }
    public LessonWithProjectionSpec(Expression<Func<Lesson, bool>> filter,
        Expression<Func<Lesson, TResult>> projection)
    {
        Query
            .Where(filter)
            .AsNoTracking()
            .Select(projection);
    }
}
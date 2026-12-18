using Ardalis.Specification;
using Prisma.Domain.Entities.QuizAggregate;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentStats;

internal sealed class StatsQuizAttemptsByStudentSpec : Specification<QuizAttempt>
{
    public StatsQuizAttemptsByStudentSpec(Guid studentId)
    {
        Query.Where(q => q.StudentId == studentId).Include(q => q.Quiz);
    }
}

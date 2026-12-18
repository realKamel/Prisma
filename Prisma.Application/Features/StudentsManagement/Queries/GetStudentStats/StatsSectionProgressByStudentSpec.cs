using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentStats;

internal sealed class StatsSectionProgressByStudentSpec : Specification<SectionProgress>
{
    public StatsSectionProgressByStudentSpec(Guid studentId)
    {
        Query.Where(sp => sp.StudentId == studentId);
    }
}

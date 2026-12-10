using Ardalis.Specification;
using Prisma.Domain.Entities.EnrollmentAggregate;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentStats;

internal sealed class StatsEnrollmentsByStudentSpec : Specification<Enrollment>
{
    public StatsEnrollmentsByStudentSpec(Guid studentId)
    {
        Query.Where(e => e.StudentId == studentId);
    }
}

using Ardalis.Specification;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Application.Features.StudentsManagement.Commands.UpdateStudent;

public sealed class StudentByIdForUpdateSpec : Specification<Student>
{
    public StudentByIdForUpdateSpec(Guid studentId, Guid teacherId)
    {
        Query.Where(s =>
            s.Id == studentId
            && s.TeacherStudents.Any(ts => ts.TeacherId == teacherId && !ts.IsKicked)
        );
    }
}

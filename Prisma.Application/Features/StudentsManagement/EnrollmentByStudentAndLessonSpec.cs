using Ardalis.Specification;
using Prisma.Domain.Entities.EnrollmentAggregate;

namespace Prisma.Application.Features.StudentsManagement;

internal sealed class EnrollmentByStudentAndLessonSpec : Specification<Enrollment>
{
    public EnrollmentByStudentAndLessonSpec(Guid studentId, Guid lessonId)
    {
        Query
            .Where(e => e.StudentId == studentId && e.Lesson!.PublicId == lessonId)
            .IgnoreQueryFilters();
    }

    public EnrollmentByStudentAndLessonSpec(Guid studentId, int lessonId)
    {
        Query.Where(e => e.StudentId == studentId && e.LessonId == lessonId).IgnoreQueryFilters();
    }
}

using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public sealed class LessonByPublicIdWithAcademicYears : Specification<Lesson>
{
    public LessonByPublicIdWithAcademicYears(Guid lessonId)
    {
        Query
            .Where(lesson => lesson.PublicId == lessonId && !lesson.IsDeleted)
            .Include(lesson => lesson.AcademicYears);
    }
}

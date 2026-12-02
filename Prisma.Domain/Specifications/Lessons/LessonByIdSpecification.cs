using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public sealed class LessonByIdSpecification : Specification<Lesson>
{
    public LessonByIdSpecification(int lessonId)
    {
        Query
            .Where(l => l.Id == lessonId)
            .Include(x => x.Assignment)
                .ThenInclude(l => l.FileObject)
            .Include(l => l.Sections)
                .ThenInclude(s => s.Video)
            .Include(x => x.LessonMaterials)
                .ThenInclude(x => x.FileObject)
            .AsSplitQuery();
    }
}

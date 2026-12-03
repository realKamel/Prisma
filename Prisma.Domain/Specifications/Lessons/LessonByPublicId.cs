using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public sealed class LessonByPublicId : Specification<Lesson>
{
    public LessonByPublicId(Guid lessonId)
    {
        Query
            .Where(l => l.PublicId == lessonId)
            .Include(x => x.Sections)
                .ThenInclude(s => s.Video)
            .Include(l => l.Assignment)
                .ThenInclude(a => a.FileObject)
            .Include(x => x.LessonMaterials)
                .ThenInclude(x => x.FileObject)
            .AsSplitQuery();
    }
}

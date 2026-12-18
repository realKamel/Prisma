using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public sealed class LessonByFileObjectIdSpec : Specification<Lesson>
{
    public LessonByFileObjectIdSpec(Guid fileId)
    {
        Query
            .Where(l =>
                l.Assignment.FileObjectId == fileId
                || l.LessonMaterials.Any(m => m.FileObjectId == fileId)
            )
            .Include(x => x.Assignment)
                .ThenInclude(l => l.FileObject)
            .Include(l => l.Sections)
                .ThenInclude(s => s.Video)
            .Include(x => x.LessonMaterials)
                .ThenInclude(x => x.FileObject)
            .AsSplitQuery();
    }
}

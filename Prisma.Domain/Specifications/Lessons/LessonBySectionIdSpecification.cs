using Ardalis.Specification;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Domain.Specifications.Lessons;

public sealed class LessonBySectionIdSpecification : Specification<Lesson>
{
    public LessonBySectionIdSpecification(int sectionId)
    {
        Query
            .Where(l => l.Sections.Any(s => s.Id == sectionId))
            .Include(x => x.Assignment)
                .ThenInclude(l => l.FileObject)
            .Include(l => l.Sections)
                .ThenInclude(s => s.Video)
            .Include(x => x.LessonMaterials)
                .ThenInclude(x => x.FileObject)
            .AsSplitQuery();
    }
}

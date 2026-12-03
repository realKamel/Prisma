using Ardalis.Specification;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;

namespace Prisma.Domain.Specifications.VideoLibrarySpecs;

public sealed class VideoLibraryById : Specification<VideoLibrary>
{
    public VideoLibraryById(int id)
    {
        Query.Where(x => x.Id == id);
    }
}

using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonMaterials;

public sealed record GetLessonMaterialsQuery(Guid Id)
    : IRequest<Result<List<GetLessonMaterialsQueryResponse>>>;

public sealed record GetLessonMaterialsQueryResponse
{
    public string Title { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string DownloadUrl { get; init; } = string.Empty;
}

public sealed record PlayerMaterialProjection
{
    public string? Title { get; init; }
    public string? ObjectKey { get; init; }
    public string Type { get; init; } = string.Empty;
}

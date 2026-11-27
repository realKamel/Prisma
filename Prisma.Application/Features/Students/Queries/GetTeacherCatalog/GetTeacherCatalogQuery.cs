using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Students.Queries.GetTeacherCatalog;

public record GetTeacherCatalogQuery(string? Search, PaginationParams Pagination)
    : IQuery<Result<TeacherCatalogResponse>>;

public sealed record TeacherDto(
    string Id,
    string FirstName,
    string SecondName,
    string Subject,
    int LessonsCount,
    bool Featured,
    string? ImageUrl,
    IReadOnlyList<AcademicYearDto> AcademicYears
);

public sealed record AcademicYearDto(string Id, string Name);

//FIXME: why to inherit ?
public sealed record TeacherCatalogResponse : PagedList<TeacherDto>
{
    public TeacherCatalogResponse(
        IReadOnlyCollection<TeacherDto> items,
        int count,
        int pageNumber,
        int pageSize,
        AcademicYearDto? studentCurrentYear
    )
        : base(items, count, pageNumber, pageSize)
    {
        StudentCurrentYear = studentCurrentYear;
    }

    public AcademicYearDto? StudentCurrentYear { get; }
}

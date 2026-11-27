using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherLessonsQuery;

public sealed record GetTeacherLessonsQuery(
    PaginationParams PaginationParams,
    string? Search = null,
    LessonStatus? Status = null,
    TeacherLessonSort Sort = TeacherLessonSort.Newest
) : IQuery<Result<TeacherLessonsResponse>>;

public sealed class TeacherLessonsRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public LessonStatus? Status { get; set; }
    public TeacherLessonSort Sort { get; set; } = TeacherLessonSort.Newest;

    public PaginationParams Pagination => new() { PageNumber = PageNumber, PageSize = PageSize };
}

/// <summary>One page of lessons plus per-status totals (ignoring search/status filters).</summary>
public sealed record TeacherLessonsResponse(
    PagedList<TeacherLessonDto> Lessons,
    TeacherLessonStatusCounts Counts
);

public sealed record TeacherLessonStatusCounts(int All, int Active, int Hidden, int Drafted);

public sealed record TeacherLessonDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public MoneyDto Money { get; init; }
    public decimal Price { get; init; }
    public int Students { get; init; }
    public LessonStatus Status { get; init; }
    public string? ThumbnailUrl { get; init; }
    public int SectionsCount { get; init; }
    public int DurationSeconds { get; init; }
    public int? CompletionRate { get; init; }
    public decimal Revenue { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}

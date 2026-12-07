using Ardalis.Result;
using MediatR;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonDetails;

public sealed record GetLessonDetailsQuery(Guid LessonId) : IRequest<Result<LessonDetailsDto>>;

public sealed record LessonDetailsDto
{
    public Guid Id { get; init; }
    public string Url { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string Teacher { get; init; } = string.Empty;
    public TimeDurationDto Duration { get; init; } = TimeDuration.Zero.ToDto();
    public int ChaptersCount { get; init; }
    public int StudentsCount { get; init; }

    public MoneyDto Money { get; init; }

    // public int ValidityDays { get; init; }
    public TimeDurationDto ValidityDuration { get; init; }
    public DateRangeDto? ValidityDateRange { get; set; }
    public string AboutText { get; init; } = string.Empty;
    public IList<string> Outcomes { get; init; } = [];
    public IList<PrerequisiteDto> Prerequisites { get; init; } = [];
    public IList<ChapterDto> Chapters { get; init; } = [];
}

public sealed record PrerequisiteDto(string Title, bool IsDone);

public sealed record ChapterDto(int Id, string Title, TimeDurationDto Duration, bool IsPreview);

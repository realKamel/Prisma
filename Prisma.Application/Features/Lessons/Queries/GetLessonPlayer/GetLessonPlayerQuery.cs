using Ardalis.Result;
using MediatR;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.ValueObjects.ContentDomain;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonPlayer;

public sealed record GetLessonPlayerQuery(Guid Id) : IRequest<Result<LessonPlayerResult>>;

public sealed record LessonPlayerResult
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public Guid EnrollmentId { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Teacher { get; init; } = string.Empty;

    public int ValidityDays { get; init; }

    public string? VideoPoster { get; init; }

    public IList<SectionDto> Sections { get; init; } = [];

    public IList<string> Outcomes { get; init; } = [];
    public bool IsEnrollmentCompleted { get; init; }
}

public sealed record SectionDto
{
    public int Id { get; init; }
    public int SectionId { get; init; }
    public string? Title { get; init; }
    public string? ThumbnailUrl { get; init; }
    public TimeDurationDto Duration { get; init; } = new();
    public bool IsCompleted { get; init; }
    public string? ContentUrl { get; init; }
    public string? PlaybackUrls { get; init; }
    public int Progress { get; init; }
    public double WatchedSeconds { get; init; }
}

public sealed record LessonPlayerProjection
{
    public Guid Id { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public string? ImageThumbnailUrl { get; init; }
    public string? Subject { get; init; }
    public FullName? TeacherName { get; init; }
    public Guid? TeacherId { get; init; }
    public List<string> Outcomes { get; init; } = [];
    public PlayerEnrollmentProjection? Enrollment { get; init; }
    public List<PlayerSectionProjection> Sections { get; init; } = [];
}

public sealed record PlayerEnrollmentProjection
{
    public Guid PublicId { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }
    public bool IsCompleted { get; init; }
}

public sealed record PlayerSectionProjection
{
    public int Id { get; init; }
    public int SortOrder { get; init; }
    public string? Title { get; init; }
    public TimeDuration? Duration { get; init; }
    public string? PlaybackId { get; init; }
    public Guid? ProviderVideoId { get; init; }
    public Uri? ThumbnailUrl { get; init; }
    public bool IsVideoReady { get; init; }
    public PlayerProgressProjection? Progress { get; init; }
}

public sealed record PlayerProgressProjection
{
    public bool IsCompleted { get; init; }
    public double WatchedSeconds { get; init; }
}

using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Abstractions.Services;
using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonPlayer;

internal sealed class GetLessonPlayerQueryHandler(
    IReadonlyAppDbContext appDbContext,
    ICurrentUserService currentUserService,
    IVideoStreamServices videoStreamServices,
    IVideoStorageService videoStorageService,
    IStorageService storageService,
    TimeProvider timeProvider
) : IRequestHandler<GetLessonPlayerQuery, Result<LessonPlayerResult>>
{
    private static readonly TimeDuration PlaybackUrlLifetime = TimeDuration.FromHours(1).Value;
    private const int DefaultValidityDays = 30;

    public async Task<Result<LessonPlayerResult>> Handle(
        GetLessonPlayerQuery request,
        CancellationToken cancellationToken
    )
    {
        var studentId = currentUserService.UserId;

        if (studentId is null)
            return Result.Unauthorized();

        var lesson = await appDbContext
            .Entity<Lesson, int>()
            .Where(lesson => lesson.PublicId == request.Id)
            .Select(lesson => new LessonPlayerProjection
            {
                Id = lesson.PublicId,
                Title = lesson.Title,
                Description = lesson.Description,
                ImageThumbnailUrl = lesson.ImageThumbnailUrl,
                Subject = lesson.Teacher.Subject,
                TeacherName = lesson.Teacher.FullName,
                TeacherId = lesson.TeacherId,
                Outcomes = lesson.Outcomes.ToList(),
                Enrollment = lesson
                    .Enrollments.Where(e => e.StudentId == studentId)
                    .Select(e => new PlayerEnrollmentProjection
                    {
                        PublicId = e.PublicId,
                        ExpiresAt = e.ExpiresAt,
                        IsCompleted = e.IsCompleted,
                    })
                    .FirstOrDefault(),
                Sections = lesson
                    .Sections.Select(s => new PlayerSectionProjection
                    {
                        Id = s.Id,
                        SortOrder = s.SortOrder,
                        Title = s.Title,
                        Duration = s.TimeDuration,
                        PlaybackId = s.PlaybackId,
                        ProviderVideoId = s.Video == null ? null : s.Video.ProviderVideoId,
                        ThumbnailUrl = s.Video == null ? null : s.Video.ThumbnailUrl,
                        IsVideoReady =
                            s.Video != null
                            && (
                                s.Video.Status == VideoStatus.Finished
                                || s.Video.Status == VideoStatus.JitPlaylistsCreated
                            ),
                        Progress = s
                            .Progresses.Where(p => p.StudentId == studentId)
                            .Select(p => new PlayerProgressProjection
                            {
                                IsCompleted = p.IsCompleted,
                                WatchedSeconds = p.WatchedSeconds,
                            })
                            .FirstOrDefault(),
                    })
                    .OrderBy(x => x.SortOrder)
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lesson is null)
            return Result.NotFound($"Lesson with id '{request.Id}' was not found");

        if (lesson.Enrollment is null)
            return Result.Forbidden("You are not enrolled in this lesson.");

        var library = await appDbContext
            .Entity<VideoLibrary, int>()
            .Where(vl =>
                vl.TeacherId == lesson.TeacherId
                && vl.Status == VideoLibraryStatus.Active
                && vl.CdnHostname != null
                && vl.ZoneSecurityKey != null
            )
            .Select(vl => new
            {
                CdnHostname = vl.CdnHostname!,
                ZoneSecurityKey = vl.ZoneSecurityKey!,
            })
            .FirstOrDefaultAsync(cancellationToken);

        var teacher = lesson.TeacherName ?? string.Empty;
        var subject = lesson.Subject ?? string.Empty;

        var expiryDays = lesson.Enrollment?.ExpiresAt is not null
            ? (int)(lesson.Enrollment.ExpiresAt.Value - timeProvider.GetUtcNow()).TotalDays
            : 0;

        var sections = new List<SectionDto>(lesson.Sections.Count);

        foreach (var section in lesson.Sections)
        {
            var playbackUrl =
                library is not null
                && section.ProviderVideoId is { } providerVideoId
                && section.IsVideoReady
                    ? videoStreamServices
                        .GenerateSecuredPlaybackUrl(
                            library.CdnHostname,
                            providerVideoId,
                            library.ZoneSecurityKey,
                            PlaybackUrlLifetime
                        )
                        .AbsoluteUri
                    : null;

            var isCompleted = section.Progress?.IsCompleted ?? false;

            sections.Add(
                new SectionDto
                {
                    Id = section.SortOrder,
                    SectionId = section.Id,
                    Title = section.Title,
                    ThumbnailUrl = section.ThumbnailUrl?.AbsoluteUri,
                    Duration = section.Duration?.ToDto() ?? new TimeDurationDto(),
                    IsCompleted = isCompleted,
                    // legacy playback id remains the fallback for older sections
                    ContentUrl =
                        section.PlaybackId is not null
                            ? await videoStorageService.GetVideoUrlAsync(section.PlaybackId)
                            : null,
                    PlaybackUrls = playbackUrl,
                    Progress = isCompleted ? 100 : 0,
                    WatchedSeconds = section.Progress?.WatchedSeconds ?? 0,
                }
            );
        }

        var videoPoster = lesson.ImageThumbnailUrl is not null
            ? await storageService.GetDownloadUrlAsync(lesson.ImageThumbnailUrl)
            : null;

        var result = new LessonPlayerResult
        {
            Id = lesson.Id,
            Title = lesson.Title ?? string.Empty,
            Category = $"{subject} · {lesson.Title}",
            EnrollmentId = lesson.Enrollment?.PublicId ?? Guid.Empty,
            Subject = subject,
            Description = lesson.Description ?? string.Empty,
            Teacher = teacher,
            VideoPoster = videoPoster,
            ValidityDays = expiryDays > 0 ? expiryDays : DefaultValidityDays,
            Outcomes = lesson.Outcomes,
            Sections = sections,
            IsEnrollmentCompleted = lesson.Enrollment?.IsCompleted ?? false,
        };

        return result;
    }
}

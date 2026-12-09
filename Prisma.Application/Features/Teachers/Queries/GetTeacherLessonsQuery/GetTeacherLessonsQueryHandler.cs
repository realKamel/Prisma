using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;
using Prisma.Domain.Specifications.ObjectStorageSpec;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherLessonsQuery;

internal sealed class GetTeacherLessonsQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IIdentityService identityService,
    IStorageService storageService
) : IQueryHandler<GetTeacherLessonsQuery, Result<TeacherLessonsResponse>>
{
    public async Task<Result<TeacherLessonsResponse>> Handle(
        GetTeacherLessonsQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;
        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var user = await identityService.FindByIdAsync(userId.Value, cancellationToken);

        if (user is null)
            return Result.NotFound();

        if (user is Assistant assistant)
        {
            if (assistant.TeacherId is null)
                return Result.Unauthorized("Assistant is not associated with a teacher.");
            userId = assistant.TeacherId;
        }

        var teacherId = userId.Value;

        var lessonRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var spec = new TeacherLessonsWithProjectionSpec<TeacherLessonsInfo>(
            teacherId,
            request.PaginationParams.PageNumber,
            request.PaginationParams.PageSize,
            request.Search,
            request.Status,
            request.Sort,
            e => new TeacherLessonsInfo(
                e.Id,
                e.Title,
                e.Price,
                e.Money,
                e.Enrollments.Count,
                e.Status,
                e.ImageThumbnailUrl,
                e.Sections.Count,
                e.TimeDuration,
                e.Enrollments.Count(x => x.IsCompleted),
                e.Payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Money.Amount),
                e.CreatedAt.Value,
                e.UpdatedAt
            )
        );

        var lessons = await lessonRepository.ListAsync(spec, cancellationToken);
        var count = await lessonRepository.CountAsync(spec, cancellationToken);
        var statuses = await lessonRepository.ListAsync(
            new TeacherLessonStatusesSpec(teacherId),
            cancellationToken
        );

        var objectStorageRepository = unitOfWork.GetOrCreateRepository<ObjectStorage, Guid>();

        var objectStorageLibrary = await objectStorageRepository.FirstOrDefaultAsync(
            new ObjectStorageByTeacherId(teacherId),
            cancellationToken
        );

        if (objectStorageLibrary is null)
        {
            return Result.Error(
                "Teacher/Workspace don't have a storing space, Please Contact Technical Support"
            );
        }

        var items = new List<TeacherLessonDto>(lessons.Count);

        foreach (var l in lessons)
        {
            var thumbnailUrl = !string.IsNullOrWhiteSpace(l.ThumbnailUrl)
                ? await storageService.GetDownloadUrlAsync(
                    objectStorageLibrary.BucketName,
                    l.ThumbnailUrl
                )
                : null;

            items.Add(
                new TeacherLessonDto
                {
                    Id = l.Id,
                    Name = l.Name,
                    Price = l.Price,
                    Money = l.Money.ToDto(),
                    Students = l.Students,
                    Status = l.Status,
                    ThumbnailUrl = thumbnailUrl,
                    SectionsCount = l.SectionsCount,
                    DurationSeconds = l.Duration.Seconds,
                    CompletionRate =
                        l.Students == 0 ? null : Math.Round(100.0 * l.CompletedCount / l.Students),
                    Revenue = l.Revenue,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt,
                }
            );
        }

        var counts = new TeacherLessonStatusCounts(
            All: statuses.Count,
            Active: statuses.Count(s => s == LessonStatus.Active),
            Hidden: statuses.Count(s => s == LessonStatus.Hidden),
            Drafted: statuses.Count(s => s == LessonStatus.Drafted)
        );

        return new TeacherLessonsResponse(
            new PagedList<TeacherLessonDto>(
                items,
                count,
                request.PaginationParams.PageNumber,
                request.PaginationParams.PageSize
            ),
            counts
        );
    }

    public sealed record TeacherLessonsInfo(
        int Id,
        string? Name,
        decimal Price,
        Money Money,
        int Students,
        LessonStatus Status,
        string? ThumbnailUrl,
        int SectionsCount,
        TimeDuration Duration,
        int CompletedCount,
        decimal Revenue,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt
    );
}

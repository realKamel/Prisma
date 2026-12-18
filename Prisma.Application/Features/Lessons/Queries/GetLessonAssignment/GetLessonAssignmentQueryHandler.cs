using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonAssignment;

internal sealed class GetLessonAssignmentQueryHandler(
    IReadonlyAppDbContext appDbContext,
    ICurrentUserService currentUserService,
    IStorageService storageService
) : IRequestHandler<GetLessonAssignmentQuery, Result<GetLessonAssignmentQueryResponse>>
{
    public async Task<Result<GetLessonAssignmentQueryResponse>> Handle(
        GetLessonAssignmentQuery request,
        CancellationToken cancellationToken
    )
    {
        var studentId = currentUserService.UserId;

        if (studentId is null)
        {
            return Result.Unauthorized();
        }

        var objectStorages = appDbContext.Entity<ObjectStorage, Guid>();

        var lessons = appDbContext.Entity<Lesson, int>();

        var query = await (
            from lesson in lessons
            join objectStorage in objectStorages on lesson.TeacherId equals objectStorage.TeacherId
            where lesson.PublicId == request.Id
            let submission = lesson.Assignment == null
                ? null
                : lesson
                    .Assignment.Submissions.Where(sub => sub.StudentId == studentId)
                    .Select(sub => new
                    {
                        sub.Title,
                        sub.Score,
                        sub.Notes,
                    })
                    .FirstOrDefault()
            select new
            {
                IsEnrolled = lesson.Enrollments.Any(e => e.StudentId == studentId),
                objectStorage.BucketName,
                Assignment = lesson.Assignment == null
                    ? null
                    : new PlayerAssignmentProjection
                    {
                        Id = lesson.Assignment.Id,
                        ContentURL = lesson.Assignment.ContentURL,
                        DueDate = lesson.Assignment.DueDate,
                        SubmissionTitle = submission == null ? null : submission.Title,
                        SubmissionGrade = submission == null ? null : submission.Score,
                        SubmissionNotes = submission == null ? null : submission.Notes,
                    },
            }
        ).FirstOrDefaultAsync(cancellationToken);

        if (query is null)
        {
            return Result.NotFound("Either the lesson is not found or the assignment is deleted");
        }

        if (!query.IsEnrolled)
        {
            return Result.Forbidden("You are not enrolled in this lesson.");
        }

        if (query.Assignment is not { } assignment)
        {
            return Result.NotFound($"Assignment is not found for lesson with id: '{request.Id}'");
        }

        var result = new GetLessonAssignmentQueryResponse
        {
            Id = assignment.Id,
            ContentURL = assignment.ContentURL is not null
                ? await storageService.GetDownloadUrlAsync(query.BucketName, assignment.ContentURL)
                : null,
            DueDate = assignment.DueDate,
            FileName = assignment.SubmissionTitle,
            SubmissionGrade = assignment.SubmissionGrade,
            SubmissionNotes = assignment.SubmissionNotes,
        };

        return result;
    }
}

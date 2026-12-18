using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Entities.LessonAggregate;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonQuiz;

internal sealed class GetLessonQuizQueryHandler(
    IReadonlyAppDbContext appDbContext,
    ICurrentUserService currentUserService
) : IRequestHandler<GetLessonQuizQuery, Result<GetLessonQuizQueryResponse>>
{
    public async Task<Result<GetLessonQuizQueryResponse>> Handle(
        GetLessonQuizQuery request,
        CancellationToken cancellationToken
    )
    {
        var studentId = currentUserService.UserId;

        if (studentId is null)
            return Result.Unauthorized();

        var lesson = await appDbContext
            .Entity<Lesson, int>()
            .Where(l => l.PublicId == request.Id)
            .Select(l => new
            {
                IsEnrolled = l.Enrollments.Any(e => e.StudentId == studentId),
                Quiz = l.QuizId == null
                    ? null
                    : new PlayerQuizProjection
                    {
                        Id = l.QuizId.Value,
                        QuestionsCount = l.Quiz!.Questions.Count,
                        TimeInMinutes = l.Quiz.TimeInMinutes,
                        TotalDegree = l.Quiz.TotalDegree,
                        IsAttempted = l.Quiz.Attempts.Any(a => a.StudentId == studentId),
                    },
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (lesson is null)
            return Result.NotFound($"Lesson with id '{request.Id}' was not found");

        if (!lesson.IsEnrolled)
            return Result.Forbidden("You are not enrolled in this lesson.");

        if (lesson.Quiz is not { } quiz)
            return Result.NotFound($"Lesson with id '{request.Id}' has no quiz");

        var result = new GetLessonQuizQueryResponse
        {
            Id = quiz.Id,
            QuestionsCount = quiz.QuestionsCount,
            DurationMinutes = quiz.TimeInMinutes.TotalMinutes,
            PassingScore = quiz.TotalDegree,
            IsAttempted = quiz.IsAttempted,
        };

        return result;
    }
}

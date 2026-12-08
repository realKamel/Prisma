using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonQuiz;

public sealed record GetLessonQuizQuery(Guid Id) : IRequest<Result<GetLessonQuizQueryResponse>>;

public sealed record GetLessonQuizQueryResponse
{
    public int Id { get; init; }
    public int QuestionsCount { get; init; }
    public double DurationMinutes { get; init; }

    // Name is part of the client contract; the value is the quiz total degree.
    public decimal PassingScore { get; init; }
    public bool IsAttempted { get; init; }
}

public sealed record PlayerQuizProjection
{
    public int Id { get; init; }
    public int QuestionsCount { get; init; }
    public TimeSpan TimeInMinutes { get; init; }
    public decimal TotalDegree { get; init; }
    public bool IsAttempted { get; init; }
}

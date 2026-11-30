using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Students.Queries.GetStudentStatsHistory;

public record GetStudentStatsHistoryQuery : IRequest<Result<StatsHistoryDto>>;

public sealed record StatsHistoryDto
{
    public IList<StatPointDto> PurchasedLessons { get; init; } = [];
    public IList<StatPointDto> CompletedLessons { get; init; } = [];
    public IList<StatPointDto> StudyHours { get; init; } = [];

    public IList<StatPointDto> TopQuizScore { get; init; } = [];
}

public record StatPointDto(DateOnly Date, double Value);

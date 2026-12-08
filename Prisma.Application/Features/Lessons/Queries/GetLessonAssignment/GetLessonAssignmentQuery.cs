using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Lessons.Queries.GetLessonAssignment;

public sealed record GetLessonAssignmentQuery(Guid Id)
    : IRequest<Result<GetLessonAssignmentQueryResponse>>;

public sealed record GetLessonAssignmentQueryResponse
{
    public int Id { get; init; }
    public string? ContentURL { get; init; }
    public DateTimeOffset? DueDate { get; init; }
    public string? FileName { get; init; }
    public decimal? SubmissionGrade { get; init; }
    public string? SubmissionNotes { get; init; }
}

public sealed record PlayerAssignmentProjection
{
    public int Id { get; init; }
    public string? ContentURL { get; init; }
    public DateTimeOffset? DueDate { get; init; }
    public string? SubmissionTitle { get; init; }
    public decimal? SubmissionGrade { get; init; }
    public string? SubmissionNotes { get; init; }
}

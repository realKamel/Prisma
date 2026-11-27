using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Students.Queries.GetStudentHistoryQuery;

public record GetPaginatedStudentHistoryQuery(PaginationParams PaginationParams)
    : IQuery<Result<PagedList<HistoryDto>>>;

public record HistoryDto(
    Guid? LessonId,
    string? ImageUrl,
    string? Title,
    string? Status,
    string? TeacherName,
    string? Subject,
    DateTimeOffset? PurchaseDate,
    DateTimeOffset? FinishAt,
    DateTimeOffset? ExpiresAt,
    decimal? QuizDegree,
    decimal? QuizScore,
    double? LessonPercentage
);

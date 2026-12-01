using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;
using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Quizzes.Queries.GetGradingList;

public record GetGradingListQuery(
    QuizScope Scope,
    string? Search,
    string? Status,
    int? QuizId,
    int Page = 1,
    int PageSize = 20
) : IQuery<Result<GradingListResponseDto>>;

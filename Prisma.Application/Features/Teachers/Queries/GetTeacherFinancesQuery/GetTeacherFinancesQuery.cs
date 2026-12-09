using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinancesQuery;

public record GetTeacherFinancesQuery(PaginationParams Pagination)
    : IQuery<Result<PagedList<TransactionDto>>>;

public record TransactionDto(
    string Id,
    string StudentName,
    string LessonTitle,
    MoneyDto Money,
    decimal PlatformFee,
    decimal NetAmount,
    DateTimeOffset? Date
);
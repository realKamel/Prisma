using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinances;

public sealed record GetTeacherFinancesQuery(PaginationParams Pagination)
    : IQuery<Result<PagedList<TransactionDto>>>;

public sealed record TransactionDto(
    string Id,
    string StudentName,
    string LessonTitle,
    MoneyDto Money,
    decimal PlatformFee,
    decimal NetAmount,
    DateTimeOffset? Date
);

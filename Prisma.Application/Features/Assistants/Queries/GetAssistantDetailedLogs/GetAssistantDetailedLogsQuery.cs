using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;

namespace Prisma.Application.Features.Assistants.Queries.GetAssistantDetailedLogs;

public record GetAssistantDetailedLogsQuery(PaginationParams Pagination, string? Type)
    : IQuery<Result<PagedList<DetailedLogItemDto>>>;

public record DetailedLogItemDto(
    long Id,
    string Area,
    string Entity,
    string? Action,
    string? Student,
    string? Grade,
    DateTimeOffset Time
);
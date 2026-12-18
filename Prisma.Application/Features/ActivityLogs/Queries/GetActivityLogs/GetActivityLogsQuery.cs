using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.ActivityLogs.Queries.GetActivityLogs;

public sealed record GetActivityLogsQuery(int Skip = 0, int Take = 20)
    : IQuery<Result<ActivityLogResponseDto>>;

public sealed record ActivityLogResponseDto(
    ActivityLogStatsDto? Stats,
    IList<ActivityEventDto> Events,
    int TotalCount
);

public sealed record ActivityLogStatsDto(
    int TotalEvents,
    int TodayEvents,
    int ActiveUsers,
    int Alerts
);

public sealed record ActivityEventDto(
    DateTimeOffset CreatedAt,
    string User,
    string Role,
    string Action,
    string TableName,
    string EntityId,
    string? Detail
);

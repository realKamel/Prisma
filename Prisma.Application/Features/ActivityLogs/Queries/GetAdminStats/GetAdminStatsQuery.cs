using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.ActivityLogs.Queries.GetAdminStats;

public sealed record GetAdminStatsQuery : IQuery<Result<AdminStatsResponseDto>>;

public sealed record AdminStatsResponseDto(
    DateTimeOffset CurrentDateTime,
    List<KpiDto> Kpis,
    decimal WeeklyTotal,
    IList<RevenueWeekDto> RevenueWeek
);

public sealed record KpiDto(string Id, decimal Value, decimal Delta);

public sealed record RevenueWeekDto(DateTimeOffset Date, decimal Amount, bool IsToday);

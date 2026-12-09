using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinanceSummary;

public sealed record GetTeacherFinanceSummaryQuery : IQuery<Result<FinanceSummaryDto>>;

public sealed record MonthlyRevenuePointDto(int Year, int Month, decimal Amount, bool IsCurrent);

/// <summary>PlatformFeeRate and MonthGrowthPercent are fractions: 0.15 means 15%.</summary>
public sealed record FinanceSummaryDto(
    decimal TotalRevenue,
    decimal MonthRevenue,
    decimal MonthGrowthPercent,
    decimal PlatformFeeRate,
    decimal PlatformFeeAmount,
    decimal NetProfit,
    IList<MonthlyRevenuePointDto> MonthlyRevenue
);

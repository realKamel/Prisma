using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinanceSummaryQuery;

public record GetTeacherFinanceSummaryQuery : IQuery<Result<FinanceSummaryDto>>;

public record MonthlyRevenuePointDto(int Year, int Month, decimal Amount, bool IsCurrent);

/// <summary>PlatformFeeRate and MonthGrowthPercent are fractions: 0.15 means 15%.</summary>
public record FinanceSummaryDto(
    decimal TotalRevenue,
    decimal MonthRevenue,
    decimal MonthGrowthPercent,
    decimal PlatformFeeRate,
    decimal PlatformFeeAmount,
    decimal NetProfit,
    List<MonthlyRevenuePointDto> MonthlyRevenue
);
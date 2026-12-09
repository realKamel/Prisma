using System.Linq.Expressions;
using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Entities.PaymentAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Teachers;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinanceSummaryQuery;

internal sealed class GetTeacherFinanceSummaryQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : IQueryHandler<GetTeacherFinanceSummaryQuery, Result<FinanceSummaryDto>>
{
    private const int TrailingMonths = 6;

    // Only the two columns the summary needs.
    private static readonly Expression<Func<Payment, RevenueRow>> Selector = p =>
        new RevenueRow(p.Money, p.PaidAt);

    public async Task<Result<FinanceSummaryDto>> Handle(
        GetTeacherFinanceSummaryQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var paymentRepository = unitOfWork.GetOrCreateRepository<Payment, int>();

        var rows = (
            await paymentRepository.ListAsync(
                new TeacherFinancesSpecification<RevenueRow>(userId.Value, Selector),
                cancellationToken
            )
        )
            .Select(r => (Amount: r.Amount.ToDto().Amount, PaidAt: r.PaidAt?.UtcDateTime))
            .ToList();

        decimal MonthSum(DateTime month) =>
            rows.Where(r =>
                    r.PaidAt is { } d && d.Year == month.Year && d.Month == month.Month
                )
                .Sum(r => r.Amount);

        var thisMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        var totalRevenue = Math.Round(rows.Sum(r => r.Amount), 2);
        var platformFee = Math.Round(totalRevenue * TeacherFinancePolicy.PlatformFeeRate, 2);

        var monthRevenue = Math.Round(MonthSum(thisMonth), 2);
        var previousRevenue = Math.Round(MonthSum(thisMonth.AddMonths(-1)), 2);

        var growth = previousRevenue > 0
            ? Math.Round((monthRevenue - previousRevenue) / previousRevenue, 4)
            : monthRevenue > 0
                ? 1m
                : 0m;

        var monthly = Enumerable
            .Range(0, TrailingMonths)
            .Select(i => thisMonth.AddMonths(-(TrailingMonths - 1 - i)))
            .Select(m => new MonthlyRevenuePointDto(
                Year: m.Year,
                Month: m.Month,
                Amount: Math.Round(MonthSum(m), 2),
                IsCurrent: m == thisMonth
            ))
            .ToList();

        return new FinanceSummaryDto(
            TotalRevenue: totalRevenue,
            MonthRevenue: monthRevenue,
            MonthGrowthPercent: growth,
            PlatformFeeRate: TeacherFinancePolicy.PlatformFeeRate,
            PlatformFeeAmount: platformFee,
            NetProfit: totalRevenue - platformFee,
            MonthlyRevenue: monthly
        );
    }
}

public record RevenueRow(Money Amount, DateTimeOffset? PaidAt);
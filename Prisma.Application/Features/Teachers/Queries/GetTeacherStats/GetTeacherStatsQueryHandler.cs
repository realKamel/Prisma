using MediatR;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Aggregates.PaymentAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Teachers;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherStats;

internal sealed class GetTeacherStatsQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetTeacherStatsQuery, TeacherStatsDto>
{
    public async Task<TeacherStatsDto> Handle(
        GetTeacherStatsQuery request,
        CancellationToken cancellationToken
    )
    {
        var now = DateTimeOffset.UtcNow;
        var startOfMonth = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var startOfLastMonth = startOfMonth.AddMonths(-1);

        var teacherRepo = unitOfWork.GetOrCreateRepository<Teacher, Guid>();
        var studentRepo = unitOfWork.GetOrCreateRepository<Student, Guid>();
        var paymentRepo = unitOfWork.GetOrCreateRepository<Payment, int>();

        var totalTeachers = await teacherRepo.CountAsync(cancellationToken);

        var newTeachersThisMonth = await teacherRepo.CountAsync(
            new NewTeachersThisMonthSpecification(startOfMonth),
            cancellationToken
        );

        var activeTeachers = await teacherRepo.CountAsync(
            new ActiveTeachersSpecification(),
            cancellationToken
        );

        var totalStudents = await studentRepo.CountAsync(cancellationToken);

        var currentMonthPayments = await paymentRepo.ListAsync(
            new CurrentMonthPaymentsSpecification(startOfMonth),
            cancellationToken
        );
        var monthRevenue = currentMonthPayments.Sum(p => p.Money.Amount);

        var lastMonthPayments = await paymentRepo.ListAsync(
            new LastMonthPaymentsSpecification(startOfMonth, startOfLastMonth),
            cancellationToken
        );
        var lastMonthRevenue = lastMonthPayments.Sum(p => p.Money.Amount);

        double revenueChangePercent =
            lastMonthRevenue > 0
                ? (double)((monthRevenue - lastMonthRevenue) / lastMonthRevenue) * 100
                : 0;

        return new TeacherStatsDto(
            totalTeachers,
            newTeachersThisMonth,
            activeTeachers,
            monthRevenue,
            Math.Round(revenueChangePercent, 1),
            totalStudents
        );
    }
}

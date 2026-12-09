using System.Linq.Expressions;
using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Services;
using Prisma.Application.Common.DTOs;
using Prisma.Domain.Entities.PaymentAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Teachers;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Teachers.Queries.GetTeacherFinancesQuery;

internal sealed class GetTeacherFinancesQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : IQueryHandler<GetTeacherFinancesQuery, Result<PagedList<TransactionDto>>>
{
    private static readonly Expression<Func<Payment, Financesinfo>> Selector = p =>
        new Financesinfo(
            Id: p.Id,
            Amount: p.Money,
            PaidAt: p.PaidAt,
            StudentFirstName: p.Student.FirstName,
            StudentLastName: p.Student.SecondName,
            LessonTitle: p.Lesson.Title
        );

    public async Task<Result<PagedList<TransactionDto>>> Handle(
        GetTeacherFinancesQuery request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        // PaginationParams caps PageSize at 50 but doesn't stop 0 or negatives.
        var pageNumber = Math.Max(1, request.Pagination.PageNumber);
        var pageSize = Math.Max(1, request.Pagination.PageSize);

        var paymentRepository = unitOfWork.GetOrCreateRepository<Payment, int>();

        var totalCount = await paymentRepository.CountAsync(
            new TeacherFinancesSpecification<Financesinfo>(userId.Value, Selector),
            cancellationToken
        );

        var payments = await paymentRepository.ListAsync(
            new TeacherFinancesSpecification<Financesinfo>(
                userId.Value,
                Selector,
                skip: (pageNumber - 1) * pageSize,
                take: pageSize
            ),
            cancellationToken
        );

        var items = payments.Select(p =>
        {
            var money = p.Amount.ToDto();
            var fee = Math.Round(money.Amount * TeacherFinancePolicy.PlatformFeeRate, 2);

            return new TransactionDto(
                Id: p.Id.ToString(),
                StudentName: p.StudentFirstName != null
                    ? $"{p.StudentFirstName} {p.StudentLastName}".Trim()
                    : "طالب غير معروف",
                LessonTitle: p.LessonTitle ?? "درس غير معروف",
                Money: money,
                PlatformFee: fee,
                NetAmount: money.Amount - fee,
                Date: p.PaidAt
            );
        });

        return new PagedList<TransactionDto>(items, totalCount, pageNumber, pageSize);
    }
}

public record Financesinfo(
    int Id,
    Money Amount,
    DateTimeOffset? PaidAt,
    string? StudentFirstName,
    string? StudentLastName,
    string? LessonTitle
);
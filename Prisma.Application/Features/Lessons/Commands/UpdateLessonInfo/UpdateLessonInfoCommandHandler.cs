using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Lessons.Commands.UpdateLessonInfo;

internal sealed class UpdateLessonInfoCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : ICommandHandler<UpdateLessonInfoCommand, Result>
{
    public async Task<Result> Handle(
        UpdateLessonInfoCommand request,
        CancellationToken cancellationToken
    )
    {
        if (currentUserService.WorkspaceId is not { } workspaceId)
            return Result.Unauthorized();

        var lesson = await unitOfWork
            .GetOrCreateRepository<Lesson, int>()
            .FirstOrDefaultAsync(
                new LessonByPublicIdWithAcademicYears(request.LessonId),
                cancellationToken
            );

        if (lesson is null)
            return Result.NotFound($"Lesson with id '{request.LessonId}' was not found");

        if (lesson.TeacherId != workspaceId)
            return Result.Forbidden("You are not the owner of this lesson.");

        var moneyResult = Money.Create(request.Price, request.Currency);

        if (!moneyResult.IsSuccess)
            return Result.Invalid(moneyResult.ValidationErrors);

        var durationResult = TimeDuration.Create(request.ValidityDurationInSeconds);

        if (!durationResult.IsSuccess)
            return Result.Invalid(durationResult.ValidationErrors);

        lesson.Title = request.Title;
        lesson.Description = request.Description;
        lesson.Price = request.Price;
        lesson.Money = moneyResult.Value;
        lesson.PrerequisiteId = request.PrerequisiteLessonId;
        lesson.Outcomes = [.. request.Outcomes];
        lesson.ValidityDuration = durationResult.Value;

        var incomingYearIds = request.AcademicYearIds.ToHashSet();

        foreach (
            var academicYear in lesson
                .AcademicYears.Where(x => !incomingYearIds.Contains(x.AcademicYearId))
                .ToList()
        )
        {
            lesson.AcademicYears.Remove(academicYear);
        }

        var existingYearIds = lesson.AcademicYears.Select(x => x.AcademicYearId).ToHashSet();

        foreach (var yearId in incomingYearIds.Except(existingYearIds))
        {
            lesson.AcademicYears.Add(
                new AcademicYearLesson { AcademicYearId = yearId, LessonId = lesson.Id }
            );
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

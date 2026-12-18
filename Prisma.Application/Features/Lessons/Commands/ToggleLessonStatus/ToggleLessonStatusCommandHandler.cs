using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Lessons.Commands.ToggleLessonStatus;

public class ToggleLessonStatusCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : ICommandHandler<ToggleLessonStatusCommand, Result>
{
    public async Task<Result> Handle(
        ToggleLessonStatusCommand request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated)
        {
            return Result.Unauthorized("User must be authenticated.");
        }

        var lessonRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lesson = await lessonRepository.GetByIdAsync(request.Id, cancellationToken);

        if (lesson is null)
            return Result.NotFound($"Lesson with id '{request.Id}' was not found");

        if (lesson.Status == LessonStatus.Drafted)
        {
            return Result.Error("Cannot toggle status for a drafted lesson.");
        }

        if (lesson.Status == LessonStatus.Hidden)
        {
            var publishResult = lesson.Publish();

            if (!publishResult.IsSuccess)
                return publishResult.Map();
        }
        //TODO:we can use this
        // else
        // {
        //     lesson.HideLesson();
        // }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.SuccessWithMessage($"Lesson status toggled successfully to {lesson}");
    }
}

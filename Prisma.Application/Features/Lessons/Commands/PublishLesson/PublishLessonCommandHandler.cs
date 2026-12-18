using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

namespace Prisma.Application.Features.Lessons.Commands.PublishLesson;

internal sealed class PublishLessonCommandHandler(IUnitOfWork unitOfWork)
    : ICommandHandler<PublishLessonCommand, Result>
{
    public async Task<Result> Handle(
        PublishLessonCommand request,
        CancellationToken cancellationToken
    )
    {
        var lessonsRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lesson = await lessonsRepository.FirstOrDefaultAsync(
            new LessonByPublicId(request.LessonId),
            cancellationToken
        );

        if (lesson is null)
        {
            return Result.NotFound();
        }

        var publishResult = lesson.Publish();

        if (!publishResult.IsSuccess)
            return publishResult.Map();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

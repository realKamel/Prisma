using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

namespace Prisma.Application.Features.Lessons.Commands.SaveLesson;

internal sealed class SaveLessonCommandHandler(IUnitOfWork unitOfWork)
    : ICommandHandler<SaveLessonCommand, Result>
{
    public async Task<Result> Handle(SaveLessonCommand request, CancellationToken cancellationToken)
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

        lesson.WithAutoPublish(request.AutoPublish);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;
using Prisma.Application.Features.Quizzes.Specifications;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Quizzes.Queries.GetLessonsAvailableForQuiz;

public sealed class GetLessonsAvailableForQuizQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
) : IQueryHandler<GetLessonsAvailableForQuizQuery, Result<List<LessonOptionDto>>>
{
    public async Task<Result<List<LessonOptionDto>>> Handle(
        GetLessonsAvailableForQuizQuery request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.WorkspaceId.HasValue)
            return Result.Unauthorized();

        var teacherId = currentUserService.WorkspaceId.Value;

        var lessonRepo = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lessons = await lessonRepo.ListAsync(
            new LessonsAvailableForQuizSpecification(teacherId),
            cancellationToken
        );

        return Result<List<LessonOptionDto>>.Success(lessons);
    }
}

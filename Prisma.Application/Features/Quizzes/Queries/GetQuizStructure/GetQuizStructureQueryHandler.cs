using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Domain.Exceptions;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Quizzes;

namespace Prisma.Application.Features.Quizzes.Queries.GetQuizStructure;

internal sealed class GetQuizStructureQueryHandler(IUnitOfWork unitOfWork)
    : IQueryHandler<GetQuizStructureQuery, QuizStructureDto>
{
    public async Task<QuizStructureDto> Handle(
        GetQuizStructureQuery request,
        CancellationToken cancellationToken
    )
    {
        var quizRepo = unitOfWork.GetOrCreateRepository<Quiz, int>();

        // Throwing (instead of returning an error Result) keeps failures out of the cache
        var quiz =
            await quizRepo.FirstOrDefaultAsync(
                new QuizStructureSpecification(request.QuizId),
                cancellationToken
            ) ?? throw new NotFoundException(nameof(Quiz), request.QuizId);

        return new QuizStructureDto
        {
            QuizId = quiz.Id,
            Title = quiz.Title ?? string.Empty,
            TeacherName = quiz.Lesson?.Teacher is not null
                ? $"{quiz.Lesson.Teacher.FirstName} {quiz.Lesson.Teacher.LastName}"
                : string.Empty,
            Subject = quiz.Lesson?.Teacher?.Subject ?? string.Empty,
            Instructions = quiz.Description ?? "لا يوجد تعليمات لهذا الإختبار",
            DurationMinutes = (int)quiz.TimeInMinutes.TotalMinutes,
            Questions = quiz
                .Questions.Select(ql =>
                {
                    var q = ql.Question;
                    List<QuizChoiceDto>? choices = null;
                    if (q is MCQQuestion mcq)
                    {
                        choices = mcq
                            .Choices.Select(c => new QuizChoiceDto
                            {
                                ChoiceId = c.Id,
                                Text = c.Text ?? string.Empty,
                            })
                            .ToList();
                    }

                    return new QuizQuestionStructureDto
                    {
                        QuestionId = q.Id,
                        Text = q.Title,
                        Type = q.Type,
                        Degree = ql.Degree,
                        Choices = choices,
                    };
                })
                .ToList(),
        };
    }
}

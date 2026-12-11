using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;
using Prisma.Domain.Entities.QuizAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Quizzes.Commands.CreateComprehensiveExam;

public sealed class CreateComprehensiveExamCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IIdentityService identityService
) : ICommandHandler<CreateComprehensiveExamCommand, Result<TeacherQuizListItemDto>>
{
    public async Task<Result<TeacherQuizListItemDto>> Handle(
        CreateComprehensiveExamCommand request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var user = await identityService.FindByIdAsync(userId.Value, cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User not found.");
        }

        if (user is Assistant assistant)
        {
            if (assistant.TeacherId is null)
                return Result.Unauthorized("Assistant is not associated with a teacher.");
            userId = assistant.TeacherId;
        }

        // بناء الأسئلة + الاختيارات
        var questions = new List<Question>();

        decimal totalDegree = 0;

        var questionRepo = unitOfWork.GetOrCreateRepository<Question, int>();

        foreach (var qDto in request.Questions)
        {
            Question question =
                qDto.Type == QuestionType.Written
                    ? new WrittenQuestion
                    {
                        Title = qDto.Text,
                        Type = qDto.Type,
                        Answer = qDto.ModelAnswer,
                    }
                    : new MCQQuestion
                    {
                        Title = qDto.Text,
                        Type = qDto.Type,
                        Choices = qDto.Choices!.Select(c => new Choice
                            {
                                Text = c.Text,
                                IsCorrect = c.IsCorrect,
                            })
                            .ToList(),
                    };

            questions.Add(question);
            questionRepo.Add(question);
            totalDegree += qDto.Degree;
        }

        var quiz = new Quiz
        {
            Title = request.Title,
            Description = request.Description,
            Scope = QuizScope.ComprehensiveExam,
            LessonId = null,
            AcademicYearId = request.AcademicYearId,
            TimeInMinutes = TimeSpan.FromMinutes(request.DurationMinutes),
            AvailableFrom = request.AvailableFrom,
            DueDate = request.DueDate,
            TotalDegree = totalDegree,
        };

        var quizRepo = unitOfWork.GetOrCreateRepository<Quiz, int>();

        quizRepo.Add(quiz);

        var questionLinks = new List<QuizQuestion>();

        for (int i = 0; i < questions.Count; i++)
        {
            questionLinks.Add(
                new QuizQuestion
                {
                    QuizId = quiz.Id,
                    QuestionId = questions[i].Id,
                    Degree = request.Questions[i].Degree,
                }
            );
        }

        var linkRepo = unitOfWork.GetOrCreateRepository<QuizQuestion, int>();

        linkRepo.AddRange(questionLinks);

        quiz.TeacherId = userId.Value;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<TeacherQuizListItemDto>.Success(
            new TeacherQuizListItemDto
            {
                QuizId = quiz.Id,
                Title = quiz.Title ?? string.Empty,
                Description = quiz.Description,
                DurationMinutes = quiz.TimeInMinutes.TotalMinutes,
                QuestionsCount = request.Questions.Count,
                TotalDegree = totalDegree,
                AvailableFrom = quiz.AvailableFrom,
                DueDate = quiz.DueDate,

                // New quiz has no attempts yet
                SubmittedCount = 0,
                PendingGradingCount = 0,
                AverageScore = null,
                Status = "active",
            },
            "تم إنشاء الاختبار بنجاح"
        );
    }
}

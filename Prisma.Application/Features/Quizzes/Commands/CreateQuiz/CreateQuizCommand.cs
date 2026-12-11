using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;
using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Quizzes.Commands.CreateQuiz;

public sealed record CreateQuizCommand(
    string Title,
    string? Description,
    QuizScope Scope,
    int? LessonId, // مطلوب لو Scope == LessonQuiz
    int? AcademicYearId, // مطلوب لو Scope == ComprehensiveExam
    int DurationMinutes,
    DateTimeOffset? AvailableFrom,
    DateTimeOffset? DueDate,
    IList<CreateQuizQuestionDto> Questions
) : ICommand<Result<TeacherQuizListItemDto>>;

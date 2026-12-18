using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;

namespace Prisma.Application.Features.Quizzes.Commands.CreateLessonQuiz;

public sealed record CreateLessonQuizCommand(
    string Title,
    string? Description,
    int? LessonId, // مطلوب لو Scope == LessonQuiz
    int DurationMinutes,
    DateTimeOffset? AvailableFrom,
    DateTimeOffset? DueDate,
    IList<CreateQuizQuestionDto> Questions
) : ICommand<Result<TeacherQuizListItemDto>>;

using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;

namespace Prisma.Application.Features.Quizzes.Commands.CreateComprehensiveExam;

public sealed record CreateComprehensiveExamCommand(
    string Title,
    string? Description,
    int? AcademicYearId,
    int DurationMinutes,
    DateTimeOffset? AvailableFrom,
    DateTimeOffset? DueDate,
    IList<CreateQuizQuestionDto> Questions
) : ICommand<Result<TeacherQuizListItemDto>>;

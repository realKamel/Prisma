using Prisma.Domain.Enums;

namespace Prisma.Application.Features.Quizzes.Dtos;

public sealed record CreateQuizQuestionDto
{
    public string Text { get; init; } = string.Empty;
    public QuestionType Type { get; init; }
    public decimal Degree { get; init; }
    public List<CreateQuizChoiceDto>? Choices { get; init; }
    public string? ModelAnswer { get; init; }
}

public sealed record CreateQuizChoiceDto
{
    public string Text { get; init; } = string.Empty;
    public bool IsCorrect { get; init; }
}

public sealed record CreateQuizResultDto
{
    public int QuizId { get; init; }
    public decimal TotalDegree { get; init; }
}

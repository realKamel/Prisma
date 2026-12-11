namespace Prisma.Application.Abstractions.Ai.QuestionAnswerGrader;

public sealed record AnswerGradingResult(
    decimal Score,
    decimal MaxScore,
    decimal Confidence,
    string? Feedback
);

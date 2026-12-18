namespace Prisma.Infrastructure.ExternalServices.Jev.DTOs;

internal sealed record SystemOneScoreAnswer(
    SystemOneQuestionType Type,
    decimal Score,
    decimal Confidence,
    Dictionary<string, string> Legend,
    Dictionary<string, decimal> Probabilities
);

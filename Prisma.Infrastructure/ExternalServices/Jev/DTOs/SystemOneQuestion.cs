namespace Prisma.Infrastructure.ExternalServices.Jev.DTOs;

internal sealed record SystemOneQuestion(
    SystemOneQuestionType Type,
    string Instructions,
    IReadOnlyList<string> Criteria
);

enum SystemOneQuestionType : byte
{
    Noul = 1,
    Choice = 2,
    Score = 3,
    Box = 4,
}

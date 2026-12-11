namespace Prisma.Application.Abstractions.Ai.QuestionAnswerGrader;

public sealed record AnswerGradingInput(
    string Question,
    string ReferenceAnswer,
    IReadOnlyList<string> AdditionalGradingPoints,
    string StudentAnswer,
    decimal MaxScore //Question's Original Mark
);

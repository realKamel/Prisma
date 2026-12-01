using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Quizzes.Commands.SaveQuizAnswer;

public sealed record SaveQuizAnswerCommand(
    int AttemptId,
    int QuestionId,
    int? ChoiceId,
    string? TextAnswer,
    long ClientSeq
) : ICommand<Result>;

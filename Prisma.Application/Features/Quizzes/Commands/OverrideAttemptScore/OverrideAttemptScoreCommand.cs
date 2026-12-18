using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;

namespace Prisma.Application.Features.Quizzes.Commands.OverrideAttemptScore;

public record OverrideAttemptScoreCommand(int AttemptId, decimal PenaltyScore)
    : ICommand<Result<OverrideScoreResultDto>>;

using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.RedeemCodes.Commands.CreateCodeBatch;

public sealed record CreateCodeBatchCommand(
    int AcademicYearId,
    int LessonId,
    int Count,
    string? Prefix
) : ICommand<Result<CreateCodeBatchResponse>>;

public sealed record CreateCodeBatchResponse(int BatchId, IList<string> Codes);

using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.RedeemCodes.Dtos;

namespace Prisma.Application.Features.RedeemCodes.Queries.GetCodeBatchDetail;

public sealed record GetCodeBatchDetailQuery(int BatchId) : IQuery<Result<CodeBatchDetailDto>>;

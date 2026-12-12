using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.RedeemCodes.Commands.RedeemCode;

public sealed record RedeemCodeCommand(string Code, Guid LessonId)
    : ICommand<Result<RedeemCodeResponse>>;

public sealed record RedeemCodeResponse(int EnrollmentId, DateTimeOffset? ExpiresAt);

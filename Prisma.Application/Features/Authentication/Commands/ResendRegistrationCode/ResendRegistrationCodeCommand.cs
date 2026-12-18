using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Authentication.Commands.ResendRegistrationCode;

public sealed record ResendRegistrationCodeCommand(string Email)
    : ICommand<Result<ResendCodeResponse>>;

public sealed record ResendCodeResponse(DateTimeOffset ResendAvailableAt);

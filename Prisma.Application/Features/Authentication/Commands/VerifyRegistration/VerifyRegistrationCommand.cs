using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Authentication.Commands.VerifyRegistration;

public sealed record VerifyRegistrationCommand(string Email, string Code) : ICommand<Result>;
using Ardalis.Result;
using FluentValidation;
using Prisma.Application.Abstractions.Email;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.Validators.ValidationExtensions;

namespace Prisma.Application.Features.Authentication.Commands.ResendRegistrationCode;

public sealed record ResendRegistrationCodeCommand(string Email) : ICommand<Result<ResendCodeResponse>>;

public sealed record ResendCodeResponse(DateTimeOffset ResendAvailableAt);
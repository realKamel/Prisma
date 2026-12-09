using FluentValidation;
using Prisma.Application.Common.Validators.ValidationExtensions;

namespace Prisma.Application.Features.Authentication.Commands.ResendRegistrationCode;

public sealed class ResendRegistrationCodeCommandValidator
    : AbstractValidator<ResendRegistrationCodeCommand>
{
    public ResendRegistrationCodeCommandValidator()
    {
        RuleFor(x => x.Email).MustBeValidEmail();
    }
}

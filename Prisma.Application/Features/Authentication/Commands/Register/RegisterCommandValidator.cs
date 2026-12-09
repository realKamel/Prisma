using FluentValidation;
using Prisma.Application.Common.Validators.ValidationExtensions;

namespace Prisma.Application.Features.Authentication.Commands.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(e => e.FirstName).MustBeValidPersonName();
        RuleFor(e => e.SecondName).MustBeValidPersonName();
        RuleFor(e => e.ThirdName).MustBeValidPersonName();
        RuleFor(e => e.LastName).MustBeValidPersonName();

        RuleFor(x => x.Email).MustBeValidEmail();
        RuleFor(x => x.Password).MustBeStrongPassword();

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty()
            .WithMessage("Confirm Password is required.")
            .Equal(x => x.Password)
            .WithMessage("Passwords do not match.");

        RuleFor(x => x.AcademicYear).NotNull().WithMessage("Grade is required.");

        // Phone numbers are checked by the handler through PhoneNumber.Create (E.164). The old
        // local-format rule would reject the +20… numbers the wizard now sends.
    }
}
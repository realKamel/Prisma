using FluentValidation;

namespace Prisma.Application.Features.RedeemCodes.Commands.RedeemCode;

public sealed class RedeemCodeCommandValidator : AbstractValidator<RedeemCodeCommand>
{
    public RedeemCodeCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MinimumLength(4).MaximumLength(20);
    }
}

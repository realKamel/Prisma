using Ardalis.Result;
using Prisma.Application.Abstractions.Email;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Authentication.Commands.Register;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Registration;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Features.Authentication.Commands.ResendRegistrationCode;

internal sealed class ResendRegistrationCodeCommandHandler(
    IUnitOfWork unitOfWork,
    IEmailService emailService
) : ICommandHandler<ResendRegistrationCodeCommand, Result<ResendCodeResponse>>
{
    public async Task<Result<ResendCodeResponse>> Handle(
        ResendRegistrationCodeCommand request,
        CancellationToken cancellationToken
    )
    {
        var now = DateTimeOffset.UtcNow;

        // Unknown email: answer exactly like a real send, so this can't be used to find out
        // who is in the middle of signing up.
        var pretend = Result.Success(
            new ResendCodeResponse(now + PendingRegistration.ResendCooldown)
        );

        var email = EmailAddress.Create(request.Email);
        if (!email.IsSuccess)
            return pretend;

        var pending = await unitOfWork
            .GetOrCreateRepository<PendingRegistration, Guid>()
            .FirstOrDefaultAsync(
                new PendingRegistrationByEmailSpec(email.Value.Value),
                cancellationToken
            );

        if (pending is null)
            return pretend;

        if (pending.NextSendAllowedAt(now) is { } allowedAt)
        {
            var seconds = (int)Math.Ceiling((allowedAt - now).TotalSeconds);
            return Result<ResendCodeResponse>.Invalid(
                new ValidationError(
                    "Email",
                    $"Please wait {seconds} seconds before asking for another code."
                )
            );
        }

        var code = pending.IssueCode(now);

        await emailService.SendAsync(
            pending.Email,
            RegistrationEmail.Subject,
            RegistrationEmail.Body(code, PendingRegistration.CodeLifetime)
        );

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new ResendCodeResponse(pending.ResendAvailableAt));
    }
}

using System.Globalization;
using System.Security.Cryptography;
using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Prisma.Application.Abstractions.Email;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Application.Features.Authentication.Commands.ForgotPassword;

internal sealed class ForgotPasswordCommandHandler(
    UserManager<User> userManager,
    IEmailService emailService,
    TimeProvider timeProvider
) : IRequestHandler<ForgotPasswordCommand, Result>
{
    public async Task<Result> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Result.SuccessWithMessage("If this email exists, a reset code was sent.");

        var code = RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString(CultureInfo.InvariantCulture);

        user.ResetPasswordCodeAttemptCount = 0;
        user.PasswordResetCode = code;
        user.PasswordResetCodeExpiry = timeProvider.GetUtcNow().AddMinutes(10);

        await userManager.UpdateAsync(user);

        await emailService.SendAsync(user.Email!, "Reset Password", $"Your code is: {code}");

        return Result.SuccessWithMessage("If this email exists, a reset code was sent.");
    }
}

internal sealed class ConfirmCodeCommandHandler(UserManager<User> userManager)
    : IRequestHandler<ConfirmCodeCommand, Result>
{
    public async Task<Result> Handle(
        ConfirmCodeCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Result.Error("Code Invalid");

        user.ResetPasswordCodeAttemptCount++;

        await userManager.UpdateAsync(user);

        if (user.ResetPasswordCodeAttemptCount > 5)
        {
            user.PasswordResetCode = null;
            user.PasswordResetCodeExpiry = null;
            await userManager.UpdateAsync(user);
            return Result.Error("Code Invalid");
        }

        if (
            user.PasswordResetCodeExpiry is null
            || DateTimeOffset.UtcNow >= user.PasswordResetCodeExpiry
        )
            return Result.Error("Code Invalid");
        if (user.PasswordResetCode is null || user.PasswordResetCode != request.Code)
            return Result.Error("Code Invalid");

        user.PasswordResetCode = null;
        user.PasswordResetCodeExpiry = null;
        user.PasswordResetConfirmed = true;
        await userManager.UpdateAsync(user);

        return Result.Success();
    }
}

internal sealed class ResetPasswordCommandHandler(UserManager<User> userManager)
    : IRequestHandler<ResetPasswordCommand, Result>
{
    public async Task<Result> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Result.Error("something went wrong");

        if (!user.PasswordResetConfirmed)
            return Result.Error("something went wrong");
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, request.NewPassword);

        if (!result.Succeeded)
            return Result.Error(string.Join(", ", result.Errors.Select(e => e.Description)));

        user.PasswordResetConfirmed = false;

        await userManager.UpdateAsync(user);

        return Result.Success();
    }
}

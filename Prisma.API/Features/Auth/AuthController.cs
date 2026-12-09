using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Prisma.API.Common;
using Prisma.API.Common.RateLimitConfigurations;
using Prisma.API.Features.Auth.Requests;
using Prisma.Application.Common.Constants;
using Prisma.Application.Common.DTOs.Auth;
using Prisma.Application.Features.Authentication.Commands.ChangePassword;
using Prisma.Application.Features.Authentication.Commands.ForgotPassword;
using Prisma.Application.Features.Authentication.Commands.Logout;
using Prisma.Application.Features.Authentication.Commands.RefreshToken;
using Prisma.Application.Features.Authentication.Commands.Register;
using Prisma.Application.Features.Authentication.Commands.ResendRegistrationCode;
using Prisma.Application.Features.Authentication.Commands.VerifyRegistration;
using Prisma.Application.Features.Authentication.Queries.GetUserInfoFromToken;

namespace Prisma.API.Features.Auth;

[EnableRateLimiting(RateLimitPolicies.Auth)]
public class AuthController(IMediator mediator, IWebHostEnvironment environment) : ApiController
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginCredentials>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancelToken
    )
    {
        var result = await mediator.Send(request.ToCommand(), cancelToken);

        if (!result.IsSuccess)
        {
            // Map the Result<LoginResponse> to Result<LoginCredentials>
            // The lambda (_ => ...) is IGNORED because IsSuccess is false.
            // This aligns the generic types so ToActionResult() works.
            var mappedError = result.Map();

            return mappedError.ToActionResult(this);
        }

        Response.Cookies.SetAuthCookies(
            result.Value.AccessToken,
            result.Value.RefreshToken,
            environment.IsDevelopment()
        );

        return result
            .Map(r => new LoginCredentials(
                r.Credentials.Id,
                r.Credentials.Email,
                r.Credentials.FirstName,
                r.Credentials.SecondName,
                r.Credentials.Role,
                r.Credentials.Permissions
            ))
            .ToActionResult(this);
    }

    /// <summary>Validates, stores a pending sign-up and emails the code. Creates no user yet.</summary>
    [HttpPost("register")]
    public async Task<Result<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancelToken
    )
    {
        return await mediator.Send(request.ToCommand(), cancellationToken: cancelToken);
    }

    /// <summary>Checks the code and creates the student. 204 on success.</summary>
    [HttpPost("registration/verify")]
    public async Task<Result> VerifyRegistration(
        [FromBody] VerifyRegistrationCommand command,
        CancellationToken cancelToken
    )
    {
        return await mediator.Send(command, cancelToken);
    }

    /// <summary>Sends a new code for a pending sign-up.</summary>
    [HttpPost("registration/resend")]
    public async Task<Result<ResendCodeResponse>> ResendRegistrationCode(
        [FromBody] ResendRegistrationCodeCommand command,
        CancellationToken cancelToken
    )
    {
        return await mediator.Send(command, cancelToken);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> RefreshToken(CancellationToken cancelToken)
    {
        var accessToken = Request.Cookies[AppCookies.AccessToken];
        var refreshToken = Request.Cookies[AppCookies.RefreshToken];

        var command = new RefreshTokenCommand(accessToken, refreshToken);

        var result = await mediator.Send(command, cancelToken);

        if (!result.IsSuccess)
        {
            var mappedError = result.Map();

            return mappedError.ToActionResult(this);
        }

        Response.Cookies.SetAuthCookies(result.Value.AccessToken, result.Value.RefreshToken);

        return result.ToActionResult(this);
    }

    [HttpPost("logout")]
    public async Task<Result> Logout(CancellationToken cancelToken)
    {
        var result = await mediator.Send(
            new LogoutCommand(Request.Cookies[AppCookies.AccessToken]),
            cancelToken
        );

        Response.Cookies.RemoveCookies(environment.IsDevelopment());

        return result;
    }

    [HttpPost("forgot-password")]
    public async Task<Result> ForgotPassword([FromBody] ForgotPasswordCommand command)
    {
        var result = await mediator.Send(command);
        return result;
    }

    [HttpPost("confirm-code")]
    public async Task<Result> ConfirmCode([FromBody] ConfirmCodeCommand command)
    {
        var result = await mediator.Send(command);

        return result;
    }

    [HttpPost("reset-password")]
    public async Task<Result> ResetPassword([FromBody] ResetPasswordCommand command)
    {
        var result = await mediator.Send(command);

        return result;
    }

    [HttpPost("change-password")]
    [Authorize]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    [ExpectedFailures(ResultStatus.Invalid, ResultStatus.Unauthorized)]
    public async Task<Result<bool>> ChangePassword(
        [FromBody] ChangePasswordCommand command,
        CancellationToken ct
    )
    {
        return await mediator.Send(command, ct);
    }

    // email-verify and confirm-email were removed: the code endpoints above replace them.

    [Authorize]
    [HttpGet("me")]
    public async Task<Result<LoginCredentials>> GetUserInfo(CancellationToken cancelToken)
    {
        return await mediator.Send(new GetUserInfoQuery(), cancelToken);
    }
}
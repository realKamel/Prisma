using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prisma.API.Common;
using Prisma.Application.Common.Constants;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoLibraryConfiguration;
using Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoProviderWebhookConfiguration;
using Prisma.Application.Features.TeacherOnboarding.Queries.TeacherOnboardingStatus;

namespace Prisma.API.Features.TeacherOnboarding;

[Authorize(Roles = $"{AppRoles.Admin}")]
public sealed class TeacherOnboardingController(ISender sender) : ApiController
{
    //TODO: teacher onboarding and workspace creation should be here as well

    [HttpPost("{teacherId:guid}/retry-video-provider-creation")]
    public async Task<Result> RetryVideoLibraryConfiguration(
        [FromRoute] Guid teacherId,
        CancellationToken cancellationToken = default
    )
    {
        return await sender.Send(
            new RetryVideoLibraryConfigurationCommand(teacherId),
            cancellationToken
        );
    }

    [HttpPost("{teacherId:guid}/retry-video-provider-webhook-configuration")]
    public async Task<Result> RetryVideoProviderWebhookConfiguration(
        [FromRoute] Guid teacherId,
        CancellationToken cancellationToken = default
    )
    {
        return await sender.Send(
            new RetryVideoProviderWebhookConfigurationCommand(teacherId),
            cancellationToken
        );
    }

    [HttpGet("teacher-onboarding-status")]
    public async Task<
        Result<PagedList<TeacherOnboardingStatusResponse>>
    > GetTeacherOnboardingStatus(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken = default
    )
    {
        return await sender.Send(
            new GetAllTeacherOnboardingStatusQuery(paginationParams),
            cancellationToken
        );
    }

    [HttpGet("{teacherId:guid}/teacher-onboarding-status")]
    public async Task<Result<TeacherOnboardingStatusResponse>> GetTeacherOnboardingStatus(
        [FromRoute] Guid teacherId,
        CancellationToken cancellationToken = default
    )
    {
        return await sender.Send(new TeacherOnboardingStatusQuery(teacherId), cancellationToken);
    }
}

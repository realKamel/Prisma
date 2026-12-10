using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Prisma.API.Common;
using Prisma.API.Common.RateLimitConfigurations;
using Prisma.Application.Common.Constants;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Students.Queries.GetPaginatedLessonsCatalog;
using Prisma.Application.Features.Students.Queries.GetPaginatedTeacherLessonsCatalog;
using Prisma.Application.Features.Teachers.Commands.ActivateTeacher;
using Prisma.Application.Features.Teachers.Commands.RequestProfilePictureUpload;
using Prisma.Application.Features.Teachers.Commands.RetryVideoLibraryCreation;
using Prisma.Application.Features.Teachers.Commands.RetryVideoProviderConfiguration;
using Prisma.Application.Features.Teachers.Commands.SuspendTeacher;
using Prisma.Application.Features.Teachers.Commands.UpdateMyProfile;
using Prisma.Application.Features.Teachers.Profile;
using Prisma.Application.Features.Teachers.Queries.GetMyProfile;
using Prisma.Application.Features.Teachers.Queries.GetPublicTeacherProfile;
using Prisma.Application.Features.Teachers.Queries.GetTeacherDashboard.GetTeacherDashboardData;
using Prisma.Application.Features.Teachers.Queries.GetTeacherDashboard.GetTeacherDashboardGraph;
using Prisma.Application.Features.Teachers.Queries.GetTeacherDashboardStatus;
using Prisma.Application.Features.Teachers.Queries.GetTeacherFinances;
using Prisma.Application.Features.Teachers.Queries.GetTeacherFinanceSummary;
using Prisma.Application.Features.Teachers.Queries.GetTeacherLessons;
using Prisma.Application.Features.Teachers.Queries.GetTeachers;
using Prisma.Application.Features.Teachers.Queries.GetTeacherStats;
using Prisma.Application.Features.Teachers.Queries.TeacherOnboardingStatus;

namespace Prisma.API.Features.Teachers;

public sealed class TeachersController(ISender mediator) : ApiController
{
    [HttpGet("dashboard")]
    [ExpectedFailures(ResultStatus.CriticalError)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<GetTeacherDashboardStatusResponse>> GetTeacherDashboardStatus(
        CancellationToken token
    )
    {
        var result = await mediator.Send(new GetTeacherDashboardStatusQuery(), token);
        return result;
    }

    [HttpGet("new-dashboard")]
    [ExpectedFailures(ResultStatus.CriticalError)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<GetTeacherDashboardResponse>> GetTeacherDashboard(
        CancellationToken token
    )
    {
        var result = await mediator.Send(new GetTeacherDashboardQuery(), token);
        return result;
    }

    [HttpGet("new-dashboard-graph")]
    [ExpectedFailures(ResultStatus.CriticalError)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<GetTeacherDashboardGraphResponse>> GetTeacherDashboardGraph(
        CancellationToken token
    )
    {
        return await mediator.Send(new GetTeacherDashboardGraphQuery(), token);
    }

    [HttpGet("lessons")]
    [ExpectedFailures(ResultStatus.CriticalError, ResultStatus.Unauthorized)]
    public async Task<Result<TeacherLessonsResponse>> GetLessons(
        [FromQuery] TeacherLessonsRequest request,
        CancellationToken ct = default
    )
    {
        var result = await mediator.Send(
            new GetTeacherLessonsQuery(
                request.Pagination,
                request.Search,
                request.Status,
                request.Sort
            ),
            ct
        );

        return result;
    }

    [HttpGet("finances")]
    [ProducesResponseType<Result<PagedList<TransactionDto>>>(StatusCodes.Status200OK)]
    [ExpectedFailures(ResultStatus.CriticalError, ResultStatus.Unauthorized)]
    public async Task<Result<PagedList<TransactionDto>>> GetTeacherFinances(
        [FromQuery] PaginationParams pagination,
        CancellationToken token
    )
    {
        return await mediator.Send(new GetTeacherFinancesQuery(pagination), token);
    }

    [HttpGet("finances/summary")]
    [ProducesResponseType<Result<FinanceSummaryDto>>(StatusCodes.Status200OK)]
    [ExpectedFailures(ResultStatus.CriticalError, ResultStatus.Unauthorized)]
    public async Task<Result<FinanceSummaryDto>> GetTeacherFinanceSummary(CancellationToken token)
    {
        return await mediator.Send(new GetTeacherFinanceSummaryQuery(), token);
    }

    [HttpGet]
    [ProducesResponseType(typeof(Result<List<TeacherDto>>), StatusCodes.Status200OK)]
    public async Task<Result<List<TeacherDto>>> GetTeachers()
    {
        var result = await mediator.Send(new GetTeachersQuery());
        return result;
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(Result<TeacherStatsDto>), StatusCodes.Status200OK)]
    public async Task<Result<TeacherStatsDto>> GetTeacherStats()
    {
        var result = await mediator.Send(new GetTeacherStatsQuery());
        return result;
    }

    [HttpPut("{id:guid}/activate")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<bool>> ActivateTeacher(Guid id)
    {
        var result = await mediator.Send(new ActivateTeacherCommand(id));
        return result;
    }

    [HttpPut("{id:guid}/suspend")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<bool>> SuspendTeacher(
        Guid id,
        [FromBody] SuspendTeacherRequest request
    )
    {
        var result = await mediator.Send(new SuspendTeacherCommand(id, request.Reason));
        return result;
    }

    [HttpGet("{id:guid}/lessons")]
    public async Task<Result<PagedList<LessonCatalogDto>>> GetLessons(
        [FromRoute] Guid id,
        [FromQuery] string? keyword,
        [FromQuery] PaginationParams pagination,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new GetPaginatedTeacherLessonsQuery(id, keyword, pagination),
            cancellationToken
        );
    }

    [HttpGet("{id:guid}/profile")]
    public async Task<Result<PublicTeacherProfileResponse>> GetTeacherProfile(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetPublicTeacherProfileQuery(id), cancellationToken);
    }

    [HttpGet("me/profile")]
    [ExpectedFailures(ResultStatus.CriticalError, ResultStatus.Unauthorized, ResultStatus.NotFound)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<MyProfileResponse>> GetMyProfile(CancellationToken ct)
    {
        return await mediator.Send(new GetMyProfileQuery(), ct);
    }

    [HttpPut("me/profile")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    [ExpectedFailures(ResultStatus.Invalid, ResultStatus.Unauthorized, ResultStatus.NotFound)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<bool>> UpdateMyProfile(
        [FromBody] UpdateMyProfileCommand command,
        CancellationToken ct
    )
    {
        return await mediator.Send(command, ct);
    }

    [HttpPost("me/profile/picture/upload-url")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    [ExpectedFailures(ResultStatus.Invalid, ResultStatus.Unauthorized, ResultStatus.NotFound)]
    [Authorize(Roles = AppRoles.Teacher)]
    public async Task<Result<RequestProfilePictureUploadResponse>> RequestProfilePictureUpload(
        [FromBody] RequestProfilePictureUploadCommand command,
        CancellationToken ct
    )
    {
        return await mediator.Send(command, ct);
    }

    [HttpPost("{teacherId:guid}/retry-video-provider-creation")]
    public async Task<Result> RetryVideoLibraryConfiguration(
        [FromRoute] Guid teacherId,
        CancellationToken cancellationToken = default
    )
    {
        return await mediator.Send(
            new RetryVideoLibraryCreationCommand(teacherId),
            cancellationToken
        );
    }

    [HttpPost("{teacherId:guid}/retry-video-provider-configuration")]
    public async Task<Result> RetryVideoProviderConfiguration(
        [FromRoute] Guid teacherId,
        CancellationToken cancellationToken = default
    )
    {
        return await mediator.Send(
            new RetryVideoProviderConfigurationCommand(teacherId),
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
        return await mediator.Send(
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
        return await mediator.Send(new TeacherOnboardingStatusQuery(teacherId), cancellationToken);
    }
}

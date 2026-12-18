using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prisma.API.Common;
using Prisma.Application.Features.ActivityLogs.Queries.GetActivityLogs;
using Prisma.Application.Features.ActivityLogs.Queries.GetAdminActivities;
using Prisma.Application.Features.ActivityLogs.Queries.GetAdminStats;

namespace Prisma.API.Features.Admins;

public sealed class AdminController(ISender mediator) : ApiController
{
    [HttpGet("activity-logs")]
    public async Task<Result<ActivityLogResponseDto>> GetActivityLogs(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20
    )
    {
        return await mediator.Send(new GetActivityLogsQuery(skip, take));
    }

    [HttpGet("stats")]
    [ProducesResponseType(typeof(Result<AdminStatsResponseDto>), StatusCodes.Status200OK)]
    public async Task<Result<AdminStatsResponseDto>> GetStats()
    {
        return await mediator.Send(new GetAdminStatsQuery());
    }

    [HttpGet("activities")]
    [ProducesResponseType(typeof(Result<List<AdminActivityDto>>), StatusCodes.Status200OK)]
    public async Task<Result<List<AdminActivityDto>>> GetActivities()
    {
        return await mediator.Send(new GetAdminActivitiesQuery());
    }
}

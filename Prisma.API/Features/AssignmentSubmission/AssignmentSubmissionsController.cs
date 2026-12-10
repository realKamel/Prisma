using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Prisma.API.Common;
using Prisma.API.Common.RateLimitConfigurations;
using Prisma.Application.Features.Assignments.Commands.DeleteAssignmentSubmission;
using Prisma.Application.Features.Assignments.Commands.SubmitAssignment;
using Prisma.Application.Features.Assignments.Queries.GetAssignmentSubmission;

namespace Prisma.API.Features.AssignmentSubmission;

[Route("api/v{version:apiVersion}/lessons/{lessonId:Guid}/assignment-submission")]
[EnableRateLimiting(RateLimitPolicies.UserWrite)]
public sealed class AssignmentSubmissionsController(ISender mediator) : ApiController
{
    [HttpGet]
    [ExpectedFailures(ResultStatus.Unauthorized, ResultStatus.NotFound)]
    public async Task<Result<AssignmentSubmissionDto?>> GetSubmission(
        Guid lessonId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetAssignmentSubmissionQuery(lessonId), cancellationToken);
    }

    [HttpPost]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid
    )]
    public async Task<Result> SubmitAssignment(
        Guid lessonId,
        IFormFile file,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new SubmitAssignmentCommand(lessonId, file), cancellationToken);
    }

    [HttpDelete]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.NotFound
    )]
    public async Task<Result> DeleteSubmission(Guid lessonId, CancellationToken cancellationToken)
    {
        return await mediator.Send(
            new DeleteAssignmentSubmissionCommand(lessonId),
            cancellationToken
        );
    }
}

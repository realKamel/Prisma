using Ardalis.Result;
using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Prisma.API.Common;
using Prisma.API.Common.RateLimitConfigurations;
using Prisma.API.Features.Lessons.RequestsAndResponses;
using Prisma.API.Filters;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Lessons.Commands.AddLesson;
using Prisma.Application.Features.Lessons.Commands.AddLessonCover;
using Prisma.Application.Features.Lessons.Commands.AddLessonMaterial;
using Prisma.Application.Features.Lessons.Commands.AttachLessonAssignment;
using Prisma.Application.Features.Lessons.Commands.ConfirmAssignmentUploaded;
using Prisma.Application.Features.Lessons.Commands.ConfirmMaterialUploaded;
using Prisma.Application.Features.Lessons.Commands.CreateLessonDetailsCommand;
using Prisma.Application.Features.Lessons.Commands.CreateLessonSection;
using Prisma.Application.Features.Lessons.Commands.DeleteLessonCommand;
using Prisma.Application.Features.Lessons.Commands.DeleteLessonMaterial;
using Prisma.Application.Features.Lessons.Commands.DetachLessonAssignment;
using Prisma.Application.Features.Lessons.Commands.PublishLesson;
using Prisma.Application.Features.Lessons.Commands.RemoveSection;
using Prisma.Application.Features.Lessons.Commands.RenewSectionUploadLink;
using Prisma.Application.Features.Lessons.Commands.SaveLesson;
using Prisma.Application.Features.Lessons.Commands.ToggleLessonStatus;
using Prisma.Application.Features.Lessons.Commands.UpdateLesson;
using Prisma.Application.Features.Lessons.Commands.UpdateLessonInfo;
using Prisma.Application.Features.Lessons.Commands.UploadLessonMaterials;
using Prisma.Application.Features.Lessons.Queries.GetLessonAssignment;
using Prisma.Application.Features.Lessons.Queries.GetLessonDetails;
using Prisma.Application.Features.Lessons.Queries.GetLessonEditorDetails;
using Prisma.Application.Features.Lessons.Queries.GetLessonExpired;
using Prisma.Application.Features.Lessons.Queries.GetLessonFormOptions;
using Prisma.Application.Features.Lessons.Queries.GetLessonMaterial;
using Prisma.Application.Features.Lessons.Queries.GetLessonMaterials;
using Prisma.Application.Features.Lessons.Queries.GetLessonPlayer;
using Prisma.Application.Features.Lessons.Queries.GetLessonQuiz;
using Prisma.Application.Features.Lessons.Queries.GetLessonStatus;

namespace Prisma.API.Features.Lessons;

public sealed class LessonsController(IMediator mediator) : ApiController
{
    [HttpGet("{id:Guid}/details")]
    public async Task<Result<LessonDetailsDto>> GetLessonDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var query = new GetLessonDetailsQuery(id);
        return await mediator.Send(query, cancellationToken);
    }

    [HttpGet("{id:Guid}/watch")]
    public async Task<Result<LessonPlayerResult>> GetLessonPlayerDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonPlayerQuery(id), cancellationToken);
    }

    [HttpGet("{id:Guid}/quiz")]
    public async Task<Result<GetLessonQuizQueryResponse>> GetLessonQuizDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonQuizQuery(id), cancellationToken);
    }

    [HttpGet("{id:Guid}/assignment")]
    public async Task<Result<GetLessonAssignmentQueryResponse>> GetLessonAssignmentDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonAssignmentQuery(id), cancellationToken);
    }

    [HttpGet("{id:Guid}/materials")]
    public async Task<Result<List<GetLessonMaterialsQueryResponse>>> GetLessonMaterialsDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonMaterialsQuery(id), cancellationToken);
    }

    [HttpGet("{id:Guid}/status")]
    public async Task<Result<LessonStatusResponse>> GetLessonStatus(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonStatusQuery(id), cancellationToken);
    }

    [HttpGet("options")]
    public async Task<Result<LessonFormOptionsResponseDto>> GetPrepDataForAdd(
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonFormOptionsQuery(), cancellationToken);
    }

    // [HttpGet("options/v2")]
    // public async Task<Result<LessonFormOptionsResponseDto>> GetPrepDataForAddV2(
    //     CancellationToken cancellationToken
    // )
    // {
    //     var query = new GetLessonFormOptionsQuery();
    //     return await mediator.Send(query, cancellationToken);
    // }

    [HttpGet("{id:Guid}/expired-details")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    public async Task<Result<LessonExpiredDto>> GetExpiredLessonDetails(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        var query = new GetLessonExpiredQuery(id);
        return await mediator.Send(query, cancellationToken);
    }

    [HttpGet("{id:int}/editor")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    public async Task<Result<LessonEditorResponseDto>> GetLessonEditorDetails(
        [FromRoute] int id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetLessonEditorDetailsQuery(id), cancellationToken);
    }

    [HttpPost]
    [Idempotent]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<CreateLessonResponse>> CreateLesson(
        [FromForm] CreateLessonDetailsCommand command,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(command, cancellationToken);
        return result;
    }

    // [HttpPost("v2")]
    // [Idempotent]
    // [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    // public async Task<Result<AddLessonResponse>> AddLesson(
    //     [FromBody] AddLessonCommand command,
    //     CancellationToken cancellationToken
    // )
    // {
    //     return await mediator.Send(command, cancellationToken);
    // }

    [HttpPost("v2")]
    [Idempotent]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<AddLessonResponse>> AddLesson(
        [FromBody] AddLessonCommand command,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(command, cancellationToken);
    }

    [HttpPost("{id:guid}/sections")]
    [Idempotent]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<
        Result<CreateSectionAndAttachVideoUploadLinkResponse>
    > CreateSectionAndAttachVideo(
        [FromRoute] Guid id,
        [FromBody] CreateSectionAndAttachVideoUploadLinkRequest request,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new CreateLessonSectionCommand(
                id,
                request.Title,
                request.VideoDurationInSeconds,
                request.IsPreviewable
            ),
            cancellationToken
        );
    }

    [HttpPatch("{id:guid}/sections/{sectionId:guid}")]
    [Idempotent]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<RenewSectionUploadLinkResponse>> RenewSectionVideoUploadLink(
        [FromRoute] Guid id,
        [FromRoute] Guid sectionId,
        [FromBody] RenewSectionUploadLinkRequest request,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new RenewSectionUploadLinkCommand(
                LessonId: id,
                SectionId: sectionId,
                VideoId: request.VideoId
            ),
            cancellationToken
        );
    }

    [HttpDelete("{id:guid}/sections/{sectionId:guid}")]
    [Idempotent]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> RemoveSection(
        [FromRoute] Guid id,
        [FromRoute] Guid sectionId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new RemoveSectionCommand(LessonId: id, SectionId: sectionId),
            cancellationToken
        );
    }

    [HttpDelete("{id:int}")]
    [Idempotent]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> DeleteLesson([FromRoute] int id, CancellationToken cancellationToken)
    {
        return await mediator.Send(new DeleteLessonCommand(id), cancellationToken);
    }

    [HttpPut("{id:int}/editor")]
    [Idempotent]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<UpdateLessonResponse>> UpdateLessonEditorDetails(
        [FromRoute] int id,
        [FromForm] UpdateLessonDetailsCommand command,
        CancellationToken cancellationToken
    )
    {
        var finalCommand = command with { Id = id };

        var result = await mediator.Send(finalCommand, cancellationToken);

        return result;
    }

    [HttpPatch("{id:int}/toggle-status")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> ToggleLessonStatus(
        [FromRoute] int id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new ToggleLessonStatusCommand(id), cancellationToken);
    }

    [HttpPost("{id:int}/materials")]
    [Consumes("multipart/form-data")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> UploadMaterials(
        [FromRoute] int id,
        [FromForm] UploadMaterialsRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new UploadLessonMaterialsCommand(id, request.Files);
        return await mediator.Send(command, cancellationToken);
    }

    [HttpPost("{id:guid}/materials")]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<AddLessonMaterialCommandResponse>> UploadMaterials2(
        [FromRoute] Guid id,
        [FromForm] AddLessonMaterialRequest request,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new AddLessonMaterialCommand(id, request.FileName, request.ContentType, request.Size),
            cancellationToken
        );
    }

    [HttpPut("{id:guid}/cover")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(11 * 1024 * 1024)] // our max is 10mb at application level
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<AddLessonMaterialCommandResponse>> SetLessonCover(
        [FromRoute] Guid id,
        [FromForm] IFormFile content,
        CancellationToken cancellationToken
    )
    {
        await using var stream = content.OpenReadStream();

        return await mediator.Send(
            new AddLessonCoverCommand(
                id,
                new FileMetadataDto(content.FileName, content.ContentType, content.Length),
                stream
            ),
            cancellationToken
        );
    }

    // [HttpDelete("{id:int}/materials/{materialId:int}")]
    // [ExpectedFailures(
    //     ResultStatus.CriticalError,
    //     ResultStatus.Error,
    //     ResultStatus.Unauthorized,
    //     ResultStatus.Invalid,
    //     ResultStatus.Unauthorized
    // )]
    // [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    // public async Task<Result> DeleteMaterial(
    //     [FromRoute] int id,
    //     [FromRoute] int materialId,
    //     CancellationToken cancellationToken
    // )
    // {
    //     var command = new DeleteLessonMaterialCommand(id, materialId);
    //     return await mediator.Send(command, cancellationToken);
    // }

    [HttpDelete("{id:guid}/materials/{materialId:int}")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> DeleteMaterial(
        [FromRoute] Guid id,
        [FromRoute] int materialId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new DeleteLessonMaterialCommand(id, materialId),
            cancellationToken
        );
    }

    [HttpPatch("{id:guid}/materials/{materialId:int}/confirm-uploaded")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> ConfirmUploaded(
        [FromRoute] Guid id,
        [FromRoute] int materialId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new ConfirmMaterialUploadedCommand(id, materialId),
            cancellationToken
        );
    }

    [HttpGet("{id:int}/materials")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    public async Task<Result<List<LessonMaterialDto>>> GetLessonMaterials(
        [FromRoute] int id,
        CancellationToken cancellationToken
    )
    {
        var query = new GetLessonMaterialQuery(id);
        var result = await mediator.Send(query, cancellationToken);
        return result;
    }

    [HttpPut("{lessonId:guid}/assignment")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result<AttachLessonAssignmentResponse>> AttachLessonAssignment(
        [FromRoute] Guid lessonId,
        AttachLessonAssignmentRequest request,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(
            new AttachLessonAssignmentCommand(
                lessonId,
                request.TotalMarks,
                request.AssignmentDueDate,
                request.File
            ),
            cancellationToken
        );
    }

    [HttpDelete("{lessonId:guid}/assignment")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid,
        ResultStatus.Unauthorized
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> DeattachLessonAssignment(
        [FromRoute] Guid lessonId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new DetachLessonAssignmentCommand(lessonId), cancellationToken);
    }

    [HttpPost("{lessonId:guid}/save")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> SaveLesson(
        [FromRoute] Guid lessonId,
        [FromBody] bool autoPublish,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new SaveLessonCommand(lessonId, autoPublish), cancellationToken);
    }

    [HttpPost("{lessonId:guid}/publish")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> PublishLesson(
        [FromRoute] Guid lessonId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new PublishLessonCommand(lessonId), cancellationToken);
    }

    [HttpPatch("{lessonId:guid}/assignment/confirm-uploaded")]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Invalid
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> ConfirmAssignmentUploaded(
        [FromRoute] Guid lessonId,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new ConfirmAssignmentUploaded(lessonId), cancellationToken);
    }

    [HttpPut("{lessonId:guid}")]
    [Idempotent]
    [ExpectedFailures(
        ResultStatus.CriticalError,
        ResultStatus.Error,
        ResultStatus.Unauthorized,
        ResultStatus.Forbidden,
        ResultStatus.Invalid
    )]
    [EnableRateLimiting(RateLimitPolicies.UserWrite)]
    public async Task<Result> UpdateLessonInfo(
        [FromRoute] Guid lessonId,
        [FromBody] UpdateLessonInfoCommand command,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(command with { LessonId = lessonId }, cancellationToken);
    }
}

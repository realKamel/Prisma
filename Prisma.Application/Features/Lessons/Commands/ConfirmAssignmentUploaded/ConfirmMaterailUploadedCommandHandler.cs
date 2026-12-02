using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Domain.Aggregates.FileObjectAggregate;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;
using Prisma.Domain.Specifications.ObjectStorageSpec;

namespace Prisma.Application.Features.Lessons.Commands.ConfirmAssignmentUploaded;

internal sealed class ConfirmAssignmentUploadedHandler(
    IUnitOfWork unitOfWork,
    IStorageService storageService
) : ICommandHandler<ConfirmAssignmentUploaded, Result>
{
    public async Task<Result> Handle(
        ConfirmAssignmentUploaded request,
        CancellationToken cancellationToken
    )
    {
        var lessonRepo = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lesson = await lessonRepo.FirstOrDefaultAsync(
            new LessonByPublicId(request.PublicLessonId),
            cancellationToken
        );

        if (lesson is null)
        {
            return Result.NotFound("Requested lesson is not found");
        }

        if (lesson.Assignment?.FileObjectId is null)
        {
            return Result.NotFound(
                "There is no supporting file for this assignment upload request"
            );
        }

        var objectId = lesson.Assignment.FileObjectId;

        var objectStorageRepository = unitOfWork.GetOrCreateRepository<ObjectStorage, Guid>();

        var library = await objectStorageRepository.FirstOrDefaultAsync(
            new ObjectStorageByFileObjectIdSpec(objectId),
            cancellationToken
        );

        if (library is null)
        {
            return Result.NotFound();
        }

        var file = library.FindFile(objectFileId: objectId);

        if (file is null)
        {
            return Result.NotFound();
        }

        if (file.FileStatus != FileStatus.PendingUpload)
        {
            return Result.Success();
        }

        var metadataResult = await storageService.GetObjectMetadataAsync(
            library.BucketName,
            file.ObjectKey,
            cancellationToken
        );

        if (!metadataResult.IsSuccess)
        {
            if (metadataResult.Status == ResultStatus.NotFound)
            {
                return Result.Invalid(new ValidationError("The file has not been uploaded yet."));
            }

            return Result.Error("Unable to verify the uploaded file.");
        }

        file.MarkUploadCompleted();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

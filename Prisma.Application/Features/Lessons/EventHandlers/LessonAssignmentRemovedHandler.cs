using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Domain.Aggregates.FileObjectAggregate.Events;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.ObjectStorageSpec;

namespace Prisma.Application.Features.Lessons.EventHandlers;

public static class FileObjectDeattachedDomainEventHandler
{
    public static async Task Handle(
        FileObjectDeattached message,
        IUnitOfWork unitOfWork,
        IStorageService storageService,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(storageService);

        var objectStorageRepo = unitOfWork.GetOrCreateRepository<ObjectStorage, Guid>();

        var objectStorage = await objectStorageRepo.FirstOrDefaultAsync(
            new ObjectStorageByFileObjectIdSpec(message.FileObjectIdToBeRemoved),
            cancellationToken
        );

        if (objectStorage is null)
            throw new InvalidOperationException("Object storage was not found.");

        var bucketName = objectStorage.BucketName;

        var fileObject = objectStorage.Files.FirstOrDefault(x =>
            x.Id == message.FileObjectIdToBeRemoved
        );

        if (fileObject is null)
        {
            return;
        }

        var result = objectStorage.RemoveFile(message.FileObjectIdToBeRemoved);

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException("Failed to remove the file from object storage.");
        }

        if (string.IsNullOrWhiteSpace(result.Value))
        {
            throw new InvalidOperationException(
                "Failed to remove the file from object storage.as no object key is provided"
            );
        }

        await storageService.DeleteObjectAsync(bucketName, result.Value, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

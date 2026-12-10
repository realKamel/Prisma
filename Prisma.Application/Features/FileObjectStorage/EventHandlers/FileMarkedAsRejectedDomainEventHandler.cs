using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.FileObjectAggregate;
using Prisma.Domain.Aggregates.FileObjectAggregate.Events;
using Prisma.Domain.Aggregates.FileObjectAggregate.Specifications;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.FileObjectStorage.EventHandlers;

public static class FileMarkedAsRejectedDomainEventHandler
{
    public static async Task<DeliverNotificationsRequest> Handle(
        FileMarkedAsRejectedDomainEvent message,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        var fileObjectRepository = unitOfWork.GetOrCreateRepository<FileObject, Guid>();

        var fileObject = await fileObjectRepository.FirstOrDefaultAsync(
            new FileObjectAndLibraryObjectSpec(message.FileId),
            cancellationToken
        );

        if (fileObject is null)
        {
            throw new InvalidOperationException($"FileObject '{message.FileId}' was not found.");
        }

        var teacherId = fileObject.ObjectStorage.TeacherId;

        var fileName = fileObject.FileName;

        var recipientIds = new HashSet<Guid> { teacherId };

        var notificationResult = Notification.Create(
            NotificationType.FileProcessingFailed,
            $"{fileName} couldn't be processed",
            "Something went wrong while processing your file. Please upload it again.",
            recipientIds
        );

        if (!notificationResult.IsSuccess)
        {
            //TODO: should be handler
        }

        var notificationsRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        notificationsRepository.Add(notificationResult);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([notificationResult.Value.Id]);
    }
}

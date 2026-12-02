using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.FileObjectAggregate;
using Prisma.Domain.Aggregates.FileObjectAggregate.Events;
using Prisma.Domain.Aggregates.FileObjectAggregate.Specifications;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.FileObjectStorage.EventHandlers;

public static class FileMarkedAsAvailableDomainEventHandler
{
    public static async Task<DeliverNotificationsRequest> Handle(
        FileMarkedAsAvailableDomainEvent message,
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

        var notification = Notification.Create(
            teacherId,
            NotificationType.FileProcessingMarkedFileAvailable,
            $"{fileName} is processed",
            "file processing is completed and is ready to be published with its lesson"
        );

        var notificationsRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        notificationsRepository.Add(notification);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([notification.Id]);
    }
}

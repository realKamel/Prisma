using Prisma.Application.Abstractions.Notification;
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
        INotificationHubService notificationHubService,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(notificationHubService);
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
            NotificationType.FileProcessingFailed,
            $"{fileName} couldn't be processed",
            "Something went wrong while processing your file. Please upload it again."
        );

        var notificationsRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        notificationsRepository.Add(notification);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([notification.Id]);
    }
}

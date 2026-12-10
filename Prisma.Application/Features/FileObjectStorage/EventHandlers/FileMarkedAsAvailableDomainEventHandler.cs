using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.FileObjectAggregate;
using Prisma.Domain.Aggregates.FileObjectAggregate.Events;
using Prisma.Domain.Aggregates.FileObjectAggregate.Specifications;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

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

        var recipientIds = new HashSet<Guid> { teacherId };

        var notifications = new List<Notification>
        {
            Notification.Create(
                NotificationType.FileProcessingMarkedFileAvailable,
                $"{fileName} is processed",
                "file processing is completed and is ready to be published with its lesson",
                recipientIds
            ),
        };

        var notificationsRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        var lessonRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lesson = await lessonRepository.FirstOrDefaultAsync(
            new LessonByFileObjectIdSpec(message.FileId),
            cancellationToken
        );

        if (lesson is not null && lesson.AutoPublish && lesson.AreAllPartsReady)
        {
            //TODO: i think user must be notified here, just ideas not fully explored
            var result = lesson.TryAutoPublish();
        }

        notificationsRepository.AddRange(notifications);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([.. notifications.Select(x => x.Id)]);
    }
}

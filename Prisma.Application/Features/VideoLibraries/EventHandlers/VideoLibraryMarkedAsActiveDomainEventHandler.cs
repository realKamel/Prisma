using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate.Events;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.VideoLibrarySpecs;

namespace Prisma.Application.Features.VideoLibraries.EventHandlers;

public static class VideoLibraryMarkedAsActiveDomainEventHandler
{
    public static async Task<DeliverNotificationsRequest?> Handle(
        VideoLibraryMarkedAsActiveDomainEvent message,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        var videoLibrary = await unitOfWork
            .GetOrCreateRepository<VideoLibrary, int>()
            .FirstOrDefaultAsync(new VideoLibraryById(message.VidoLibraryId), cancellationToken);

        if (videoLibrary is null)
        {
            throw new InvalidOperationException(
                $"VideoLibrary '{message.VidoLibraryId}' was not found."
            );
        }

        // No notification is needed for an already active videoLibrary.
        if (videoLibrary.Status != VideoLibraryStatus.Active)
        {
            return null;
        }

        var teacher = await unitOfWork
            .GetOrCreateRepository<Teacher, Guid>()
            .GetByIdAsync(videoLibrary.TeacherId, cancellationToken);

        //TODO: we must notify the admin here no the teacher(or we can but using another way)

        if (teacher is null)
        {
            throw new InvalidOperationException(
                $"teacher '{message.VidoLibraryId}' was not found."
            );
        }

        var notifications = new List<Notification>();
        var recipientIds = new HashSet<Guid>() { videoLibrary.TeacherId };
        notifications.Add(
            Notification.Create(
                NotificationType.Announcement,
                "Video Library Provisioning Completed",
                $"All things is set up for Video Library of Workspace/Teacher: {teacher.FullName.DisplayName} have been processed successfully. Video Library ready & Active",
                recipientIds
            )
        );

        unitOfWork.GetOrCreateRepository<Notification, Guid>()?.AddRange(notifications);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([.. notifications.Select(n => n.Id)]);
    }
}

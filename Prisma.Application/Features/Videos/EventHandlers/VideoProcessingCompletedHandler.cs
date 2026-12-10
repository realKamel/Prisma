using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Aggregates.VideoLibraryAggregate.Events;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

namespace Prisma.Application.Features.Videos.EventHandlers;

public static class VideoProcessingCompletedHandler
{
    public static async Task<DeliverNotificationsRequest?> Handle(
        VideoProcessingCompletedEvent message,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        if (message.OwnerSectionId is null)
        {
            throw new InvalidOperationException(
                "Video processing event has no associated Section."
            );
        }

        var lesson = await unitOfWork
            .GetOrCreateRepository<Lesson, int>()
            .FirstOrDefaultAsync(
                new LessonBySectionIdSpecification(message.OwnerSectionId.Value),
                cancellationToken
            );

        if (lesson is null)
        {
            throw new InvalidOperationException(
                $"There is no Lesson associate with a section with id :'{message.OwnerSectionId}'"
            );
        }

        // No notification is needed for an already active lesson.
        if (lesson.Status == LessonStatus.Active)
        {
            return null;
        }

        if (lesson.Sections.Count == 0 || !lesson.Sections.All(s => s.IsReady))
        {
            return null;
        }

        var notifications = new List<Notification>();
        var recipientIds = new HashSet<Guid> { lesson.TeacherId.Value };

        notifications.Add(
            Notification.Create(
                NotificationType.VideoProcessingCompleted,
                "Lesson processing completed",
                $"All videos in your lesson '{lesson.Title}' have been processed successfully. Your lesson is ready.",
                recipientIds
            )
        );

        if (lesson.AutoPublish && lesson.AreAllPartsReady)
        {
            var result = lesson.Publish();

            if (!result.IsSuccess)
            {
                lesson.MarkPublishFailed();
            }
        }

        unitOfWork.GetOrCreateRepository<Notification, Guid>()?.AddRange(notifications);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([.. notifications.Select(n => n.Id)]);
    }
}

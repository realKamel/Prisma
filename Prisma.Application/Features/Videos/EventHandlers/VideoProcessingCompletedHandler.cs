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

        if (message.OwnerLessonId is null)
        {
            throw new InvalidOperationException("Video processing event has no associated lesson.");
        }

        var lesson = await unitOfWork
            .GetOrCreateRepository<Lesson, int>()
            .FirstOrDefaultAsync(
                new LessonByIdSpecification(message.OwnerLessonId.Value),
                cancellationToken
            );

        if (lesson is null)
        {
            throw new InvalidOperationException($"Lesson '{message.OwnerLessonId}' was not found.");
        }

        // No notification is needed for an already active lesson.
        if (lesson.Status == LessonStatus.Active)
            return null;

        if (lesson.Sections.Count == 0 || !lesson.Sections.All(s => s.IsReady))
            return null;

        var notification = Notification.Create(
            lesson.TeacherId.Value,
            NotificationType.VideoProcessingCompleted,
            "Lesson processing completed",
            $"All videos in your lesson '{lesson.Title}' have been processed successfully. Your lesson is ready.",
            lesson.TeacherId
        );

        unitOfWork.GetOrCreateRepository<Notification, Guid>()?.Add(notification);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([notification.Id]);
    }
}

using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.DomainEvents.LessonEvents;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

namespace Prisma.Application.Features.Lessons.EventHandlers;

public static class LessonPublishedDomainEventHandler
{
    public static async Task<DeliverNotificationsRequest> Handle(
        LessonPublishedDomainEvent message,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        var lessonsRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();
        var lesson = await lessonsRepository.FirstOrDefaultAsync(
            new LessonByIdSpecification(message.LessonId),
            cancellationToken
        );

        if (lesson is null)
        {
            throw new InvalidOperationException("the lesson doesn't exist");
        }

        if (!lesson.TeacherId.HasValue)
        {
            throw new InvalidOperationException("Lesson Must be connected to workspace/teacher");
        }

        var recipientIds = new HashSet<Guid> { lesson.TeacherId.Value };

        var notificationResult = Notification.Create(
            NotificationType.LessonPublished,
            "Lesson is published",
            $"lesson is :{lesson.Title} is published and available for the entier workspace",
            recipientIds
        );

        if (!notificationResult.IsSuccess)
        {
            //TODO: should be handler
        }

        var notificationRepo = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        notificationRepo.Add(notificationResult);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeliverNotificationsRequest([notificationResult.Value.Id]);
    }
}

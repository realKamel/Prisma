using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;

public sealed class MarkNotificationsAsReadCommandHandler(
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider
) : ICommandHandler<MarkNotificationAsReadCommand, Result>
{
    public async Task<Result> Handle(
        MarkNotificationAsReadCommand request,
        CancellationToken cancellationToken
    )
    {
        var notificationRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        var notification = await notificationRepository.GetByIdAsync(
            request.NotificationId,
            cancellationToken
        );

        if (notification is null)
        {
            return Result.NotFound();
        }

        notification.MarkAsRead(timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

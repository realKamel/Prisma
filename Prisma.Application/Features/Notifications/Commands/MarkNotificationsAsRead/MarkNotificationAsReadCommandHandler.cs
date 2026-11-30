using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;

internal sealed class MarkNotificationsAsReadCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    TimeProvider timeProvider
) : ICommandHandler<MarkNotificationAsReadCommand, Result>
{
    public async Task<Result> Handle(
        MarkNotificationAsReadCommand request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.UserId.HasValue)
        {
            return Result.Unauthorized();
        }

        var notificationRepository = unitOfWork.GetOrCreateRepository<Notification, Guid>();

        var notification = await notificationRepository.GetByIdAsync(
            request.NotificationId,
            cancellationToken
        );

        // Someone else's notification is reported as missing rather than forbidden,
        // so the endpoint cannot be used to probe which ids exist.
        if (notification is null || notification.UserId != currentUserService.UserId.Value)
        {
            return Result.NotFound();
        }

        notification.MarkAsRead(timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

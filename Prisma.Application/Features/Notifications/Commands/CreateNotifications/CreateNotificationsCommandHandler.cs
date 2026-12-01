using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;
using Wolverine;

namespace Prisma.Application.Features.Notifications.Commands.CreateNotifications;

//TODO: this is for now, we should consider add notification type, workspace targeting
internal sealed class CreateNotificationsHandler(IUnitOfWork unitOfWork, IMessageBus messageBus)
    : ICommandHandler<CreateNotificationsCommand, Result>
{
    public async Task<Result> Handle(
        CreateNotificationsCommand request,
        CancellationToken cancellationToken
    )
    {
        var userIds = request.UserIds.ToHashSet();

        if (userIds.Count == 0)
        {
            return Result.Success();
        }

        var notifications = userIds
            .Select(userId =>
                Notification.Create(
                    userId,
                    type: NotificationType.Announcement,
                    request.Title,
                    request.Message,
                    request.WorkspaceId,
                    request.Data
                )
            )
            .ToArray();

        unitOfWork.GetOrCreateRepository<Notification, Guid>().AddRange(notifications);

        //FIXME: failure cases ?
        await messageBus.PublishAsync(
            new DeliverNotificationsRequest([.. notifications.Select(x => x.Id)])
        );

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

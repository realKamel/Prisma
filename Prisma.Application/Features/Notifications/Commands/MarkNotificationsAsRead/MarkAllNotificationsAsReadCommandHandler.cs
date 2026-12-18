using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Aggregates.NotificationAggregate.Specifications;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;

internal sealed class MarkAllNotificationsAsReadCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    TimeProvider timeProvider
) : ICommandHandler<MarkAllNotificationsAsReadCommand, Result>
{
    public async Task<Result> Handle(
        MarkAllNotificationsAsReadCommand request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.UserId.HasValue)
        {
            return Result.Unauthorized();
        }

        var recipientId = currentUserService.UserId.Value;

        var repository = unitOfWork.GetOrCreateRepository<NotificationRecipient, Guid>();

        var unread = await repository.ListAsync(
            new UnreadNotificationsOfRecipientSpec(recipientId),
            cancellationToken
        );

        if (unread.Count == 0)
        {
            return Result.Success();
        }

        var readAt = timeProvider.GetUtcNow();

        foreach (var recipient in unread)
        {
            recipient.MarkAsRead(readAt);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

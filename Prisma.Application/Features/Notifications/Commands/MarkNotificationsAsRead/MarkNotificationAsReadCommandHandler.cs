using Ardalis.Result;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;

internal sealed class MarkNotificationAsReadCommandHandler(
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

        var recipientRepository = unitOfWork.GetOrCreateRepository<NotificationRecipient, Guid>();

        var recipient = await recipientRepository.GetByIdAsync(
            request.NotificationId,
            cancellationToken
        );

        // Hide notifications belonging to other users.
        if (recipient is null || recipient.RecipientId != currentUserService.UserId.Value)
        {
            return Result.NotFound();
        }

        recipient.MarkAsRead(timeProvider.GetUtcNow());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

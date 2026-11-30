using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Application.Features.Notifications.Queries.GetUnreadNotificationCount;

internal sealed class GetUnreadNotificationCountQueryHandler(
    ICurrentUserService currentUserService,
    IReadonlyAppDbContext appDbContext
) : IQueryHandler<GetUnreadNotificationCountQuery, Result<int>>
{
    public async Task<Result<int>> Handle(
        GetUnreadNotificationCountQuery request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.UserId.HasValue)
        {
            return Result.Unauthorized();
        }

        var userId = currentUserService.UserId.Value;

        var count = await appDbContext
            .Entity<Notification, Guid>()
            .CountAsync(x => x.UserId == userId && x.ReadAt == null, cancellationToken);

        return Result.Success(count);
    }
}

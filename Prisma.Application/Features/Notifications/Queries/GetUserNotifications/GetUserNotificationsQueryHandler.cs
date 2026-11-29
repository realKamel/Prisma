using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Entities.UserAggregate;

namespace Prisma.Application.Features.Notifications.Queries.GetUserNotifications;

internal sealed class GetUserNotificationsQueryHandler(
    ICurrentUserService currentUserService,
    IReadonlyAppDbContext appDbContext
)
    : IQueryHandler<
        GetUserNotificationsQuery,
        Result<CursorPagedList<NotificationDto, NotificationsQueryCursor>>
    >
{
    public async Task<Result<CursorPagedList<NotificationDto, NotificationsQueryCursor>>> Handle(
        GetUserNotificationsQuery request,
        CancellationToken cancellationToken
    )
    {
        if (!currentUserService.IsAuthenticated || !currentUserService.UserId.HasValue)
        {
            return Result.Unauthorized();
        }

        var userId = currentUserService.UserId.Value;

        var query = appDbContext.Entity<Notification, Guid>().Where(x => x.UserId == userId);

        if (request.Before.HasValue)
        {
            query = query.Where(x => x.CreatedAt < request.Before.Value);
        }

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(request.PageSize + 1)
            .Select(x => new NotificationDto(
                Id: x.Id,
                Title: x.Title,
                Message: x.Message,
                CreatedAt: x.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        var hasMore = items.Count > request.PageSize;

        if (hasMore)
        {
            items.RemoveAt(request.PageSize);
        }

        var lastItem = items.LastOrDefault();

        var nextCursor =
            hasMore && lastItem is not null
                ? new NotificationsQueryCursor(lastItem.CreatedAt)
                : null;

        return new CursorPagedList<NotificationDto, NotificationsQueryCursor>(items, nextCursor);
    }
}

using Ardalis.Result;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Domain.Aggregates.NotificationAggregate;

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

        var recipientId = currentUserService.UserId.Value;

        IQueryable<NotificationRecipient> query = appDbContext
            .Entity<NotificationRecipient, Guid>()
            .Where(x => x.RecipientId == recipientId);

        if (request.Before is { } cursor)
        {
            query = query.Where(x =>
                x.Notification.CreatedAt < cursor.CreatedAt
                || (
                    x.Notification.CreatedAt == cursor.CreatedAt
                    && x.NotificationId.CompareTo(cursor.NotificationId) < 0
                )
            );
        }

        var items = await query
            .OrderByDescending(x => x.Notification.CreatedAt)
            .ThenByDescending(x => x.NotificationId)
            .Take(request.PageSize + 1)
            .Select(x => new NotificationDto(
                x.Notification.Id,
                x.Notification.Type,
                x.Notification.Title,
                x.Notification.Message,
                x.Notification.CreatedAt,
                x.ReadAt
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
                ? new NotificationsQueryCursor(lastItem.CreatedAt!.Value, lastItem.Id)
                : null;

        return Result.Success(
            new CursorPagedList<NotificationDto, NotificationsQueryCursor>(items, nextCursor)
        );
    }
}

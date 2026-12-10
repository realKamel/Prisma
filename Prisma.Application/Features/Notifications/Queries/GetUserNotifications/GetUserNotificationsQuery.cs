using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Notifications.DTOs;

namespace Prisma.Application.Features.Notifications.Queries.GetUserNotifications;

public sealed record NotificationsQueryCursor(DateTimeOffset CreatedAt, Guid NotificationId);

public sealed record GetUserNotificationsQuery(
    NotificationsQueryCursor? Before = null,
    int PageSize = 30
) : IQuery<Result<CursorPagedList<NotificationDto, NotificationsQueryCursor>>>;

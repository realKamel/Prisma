using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prisma.API.Common;
using Prisma.Application.Common.DTOs;
using Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;
using Prisma.Application.Features.Notifications.DTOs;
using Prisma.Application.Features.Notifications.Queries.GetUnreadNotificationCount;
using Prisma.Application.Features.Notifications.Queries.GetUserNotifications;

namespace Prisma.API.Features.Notifications;

[Authorize]
public sealed class NotificationsController(ISender mediator) : ApiController
{
    [HttpGet]
    public async Task<
        Result<CursorPagedList<NotificationDto, NotificationsQueryCursor>>
    > GetNotifications(
        [FromQuery] DateTimeOffset? before,
        [FromQuery] int pageSize = 30,
        CancellationToken cancellationToken = default
    )
    {
        return await mediator.Send(
            new GetUserNotificationsQuery(before, pageSize),
            cancellationToken
        );
    }

    [HttpGet("unread-count")]
    public async Task<Result<int>> GetUnreadCount(CancellationToken cancellationToken)
    {
        return await mediator.Send(new GetUnreadNotificationCountQuery(), cancellationToken);
    }

    [HttpPut("{id:guid}/read")]
    public async Task<Result> MarkAsReadNotification(
        [FromRoute] Guid id,
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new MarkNotificationAsReadCommand(id), cancellationToken);
    }

    [HttpPut("read")]
    public async Task<Result> MarkAllNotificationsAsRead(CancellationToken cancellationToken)
    {
        return await mediator.Send(new MarkAllNotificationsAsReadCommand(), cancellationToken);
    }
}

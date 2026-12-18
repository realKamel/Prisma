using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Prisma.Application.Abstractions.Notification;

namespace Prisma.API.Features.Notifications;

[Authorize]
public sealed class NotificationHub : Hub<INotificationHubClient>;

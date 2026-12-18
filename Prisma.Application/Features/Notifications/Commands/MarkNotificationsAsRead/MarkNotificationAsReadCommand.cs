using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;

public sealed record MarkNotificationAsReadCommand(Guid NotificationId) : ICommand<Result>;

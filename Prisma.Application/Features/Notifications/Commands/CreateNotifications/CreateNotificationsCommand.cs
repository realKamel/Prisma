using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Notifications.Commands.CreateNotifications;

public sealed record CreateNotificationsCommand(
    IReadOnlyCollection<Guid> UserIds,
    string Title,
    string Message,
    string Type,
    Guid? WorkspaceId = null,
    string? Data = null
) : ICommand<Result>;

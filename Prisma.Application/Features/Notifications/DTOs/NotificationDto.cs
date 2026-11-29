namespace Prisma.Application.Features.Notifications.DTOs;

// public sealed record NotificationDto(
//     Guid Id,
//     Guid UserId,
//     Guid? WorkspaceId,
//     string Title,
//     string Message,
//     string? Data,
//     DateTimeOffset CreatedAt
// );

public sealed record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    DateTimeOffset? CreatedAt
);

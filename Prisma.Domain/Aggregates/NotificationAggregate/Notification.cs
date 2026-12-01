using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.NotificationAggregate;

public sealed class Notification : BaseEntity<Guid>
{
    public const int MaxTitleLength = 150;
    public const int MaxMessageLength = 2000;
    public const int MaxDataLength = 4000;

    public Guid UserId { get; private set; }
    public Guid? WorkspaceId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public string? Data { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }

    private Notification() { }

    public static Notification Create(
        Guid userId,
        NotificationType type,
        string title,
        string message,
        Guid? workspaceId = null,
        string? data = null
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        return new Notification
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            WorkspaceId = workspaceId,
            Type = type,
            Title = title,
            Message = message,
            Data = data,
        };
    }

    public void MarkAsRead(DateTimeOffset readAt)
    {
        ReadAt ??= readAt;
    }
}

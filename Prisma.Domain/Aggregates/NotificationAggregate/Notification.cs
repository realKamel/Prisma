using Ardalis.Result;
using Prisma.Domain.Common;

namespace Prisma.Domain.Aggregates.NotificationAggregate;

public sealed class Notification : BaseEntity<Guid>
{
    public const int MaxTitleLength = 150;
    public const int MaxMessageLength = 2000;
    public const int MaxDataLength = 4000;

    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public string? Data { get; private set; }

    public ICollection<NotificationRecipient> Recipients { get; private set; } = [];

    private Notification() { }

    public static Result<Notification> Create(
        NotificationType type,
        string title,
        string message,
        IReadOnlySet<Guid> recipientIds,
        string? data = null
    )
    {
        ArgumentNullException.ThrowIfNull(recipientIds);

        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors.Add(new ValidationError(nameof(Title), "Title is required."));
        }
        else if (title.Length > MaxTitleLength)
        {
            errors.Add(
                new ValidationError(
                    nameof(Title),
                    $"Title cannot exceed {MaxTitleLength} characters."
                )
            );
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            errors.Add(new ValidationError(nameof(Message), "Message is required."));
        }
        else if (message.Length > MaxMessageLength)
        {
            errors.Add(
                new ValidationError(
                    nameof(Message),
                    $"Message cannot exceed {MaxMessageLength} characters."
                )
            );
        }

        if (data?.Length > MaxDataLength)
        {
            errors.Add(
                new ValidationError(nameof(Data), $"Data cannot exceed {MaxDataLength} characters.")
            );
        }

        if (recipientIds.Count == 0)
        {
            errors.Add(
                new ValidationError(nameof(recipientIds), "At least one recipient is required.")
            );
        }
        else if (recipientIds.Contains(Guid.Empty))
        {
            errors.Add(new ValidationError(nameof(recipientIds), "Recipient IDs cannot be empty."));
        }

        if (errors.Count > 0)
        {
            return Result<Notification>.Invalid(errors);
        }

        var notification = new Notification
        {
            Id = Guid.CreateVersion7(),
            Type = type,
            Title = title,
            Message = message,
            Data = data,
        };

        foreach (var recipientId in recipientIds)
        {
            notification.AddRecipient(recipientId);
        }

        return Result<Notification>.Success(notification);
    }

    public void AddRecipient(Guid recipientId)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(recipientId, Guid.Empty);

        if (Recipients.Any(x => x.RecipientId == recipientId))
        {
            return;
        }

        Recipients.Add(NotificationRecipient.Create(Id, recipientId));
    }
}

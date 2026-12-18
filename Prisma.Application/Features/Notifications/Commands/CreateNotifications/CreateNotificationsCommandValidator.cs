using FluentValidation;
using Prisma.Domain.Aggregates.NotificationAggregate;

namespace Prisma.Application.Features.Notifications.Commands.CreateNotifications;

internal sealed class CreateNotificationsCommandValidator
    : AbstractValidator<CreateNotificationsCommand>
{
    public CreateNotificationsCommandValidator()
    {
        RuleFor(x => x.UserIds)
            .NotEmpty()
            .WithName(nameof(CreateNotificationsCommand.UserIds))
            .WithMessage("{PropertyName} must contain at least one user.")
            .Must(ids => ids.All(id => id != Guid.Empty))
            .WithMessage("{PropertyName} cannot contain empty GUIDs.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithName(nameof(CreateNotificationsCommand.Title))
            .WithMessage("{PropertyName} is required.")
            .MaximumLength(Notification.MaxTitleLength)
            .WithMessage("{PropertyName} must not exceed {MaxLength} characters.");

        RuleFor(x => x.Message)
            .NotEmpty()
            .WithName(nameof(CreateNotificationsCommand.Message))
            .WithMessage("{PropertyName} is required.")
            .MaximumLength(Notification.MaxMessageLength)
            .WithMessage("{PropertyName} must not exceed {MaxLength} characters.");

        RuleFor(x => x.WorkspaceId)
            .Must(id => id is null || id != Guid.Empty)
            .WithName(nameof(CreateNotificationsCommand.WorkspaceId))
            .WithMessage("{PropertyName} cannot be an empty GUID.");

        RuleFor(x => x.Data)
            .MaximumLength(Notification.MaxDataLength)
            .WithName(nameof(CreateNotificationsCommand.Data))
            .WithMessage("{PropertyName} must not exceed {MaxLength} characters.");
    }
}

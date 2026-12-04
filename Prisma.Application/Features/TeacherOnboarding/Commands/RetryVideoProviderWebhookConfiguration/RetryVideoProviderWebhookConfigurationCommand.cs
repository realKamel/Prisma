using Ardalis.Result;
using Prisma.Application.Abstractions.Authorization;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.Constants;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoProviderWebhookConfiguration;

public sealed class RetryVideoProviderWebhookConfigurationCommand(Guid TeacherId)
    : ICommand<Result>,
        IAuthorizableRequest
{
    public IReadOnlyList<string> RequiredRoles { get; } = [AppRoles.Admin];
    public IReadOnlyList<string> RequiredPermissions { get; } = [];
}

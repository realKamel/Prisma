using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoProviderWebhookConfiguration;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryWorkspaceObjectStorageCreation;

public sealed class RetryVideoProviderWebhookConfigurationCommandHandler
    : ICommandHandler<RetryVideoProviderWebhookConfigurationCommand, Result>
{
    public async Task<Result> Handle(
        RetryVideoProviderWebhookConfigurationCommand request,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}

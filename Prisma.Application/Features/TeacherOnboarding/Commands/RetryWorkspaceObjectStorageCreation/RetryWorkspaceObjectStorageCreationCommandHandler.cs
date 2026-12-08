using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryWorkspaceObjectStorageCreation;

public sealed class RetryVideoProviderWebhookConfigurationCommandHandler
    : ICommandHandler<RetryWorkspaceObjectStorageCreationCommand, Result>
{
    public async Task<Result> Handle(
        RetryWorkspaceObjectStorageCreationCommand request,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}

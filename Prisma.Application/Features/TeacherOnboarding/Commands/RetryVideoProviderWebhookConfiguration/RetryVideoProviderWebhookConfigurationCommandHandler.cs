using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoProviderWebhookConfiguration;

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

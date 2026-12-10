using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Commands.RetryVideoProviderConfiguration;

public sealed class RetryVideoProviderWebhookConfigurationCommandHandler
    : ICommandHandler<RetryVideoProviderConfigurationCommand, Result>
{
    public async Task<Result> Handle(
        RetryVideoProviderConfigurationCommand request,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}

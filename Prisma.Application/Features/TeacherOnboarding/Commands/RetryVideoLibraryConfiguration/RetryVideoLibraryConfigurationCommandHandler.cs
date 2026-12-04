using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoLibraryConfiguration;

public sealed record RetryVideoLibraryConfigurationCommandHandler
    : ICommandHandler<RetryVideoLibraryConfigurationCommand, Result>
{
    public async Task<Result> Handle(
        RetryVideoLibraryConfigurationCommand request,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}

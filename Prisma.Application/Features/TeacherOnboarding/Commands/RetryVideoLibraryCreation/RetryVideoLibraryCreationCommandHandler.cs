using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.TeacherOnboarding.Commands.RetryVideoLibraryCreation;

public sealed record RetryVideoLibraryCreationCommandHandler
    : ICommandHandler<RetryVideoLibraryCreationCommand, Result>
{
    public async Task<Result> Handle(
        RetryVideoLibraryCreationCommand request,
        CancellationToken cancellationToken
    )
    {
        throw new NotImplementedException();
    }
}

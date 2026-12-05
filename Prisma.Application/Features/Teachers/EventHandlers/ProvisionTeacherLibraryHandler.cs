using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Features.Teachers.Messages;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.DomainEvents;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.VideoLibrarySpecs;

namespace Prisma.Application.Features.Teachers.EventHandlers;

public static class ProvisionTeacherLibraryHandler
{
    public static async Task<WorkspaceVideoProviderCredentialsConfigured?> Handle(
        TeacherCreatedDomainEvent message,
        IUnitOfWork unitOfWork,
        IVideoLibraryService videoLibraryService,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(unitOfWork);
        ArgumentNullException.ThrowIfNull(videoLibraryService);

        var repository = unitOfWork.GetOrCreateRepository<VideoLibrary, int>();

        var library = await repository.FirstOrDefaultAsync(
            new VideoLibraryByTeacherId(message.TeacherId),
            cancellationToken
        );

        if (library is null)
        {
            throw new InvalidOperationException(
                $"Video library not found for teacher {message.TeacherId}."
            );
        }

        if (library.Status.IsReady)
        {
            return null;
        }

        if (library.ProviderLibraryId is not null)
        {
            return new WorkspaceVideoProviderCredentialsConfigured(library.Id);
        }

        var result = await videoLibraryService.CreateLibraryAsync(
            VideoLibrary.GenerateLibraryName(message.TeacherId),
            EncodingTier.Free,
            enabledResolutions: "480p,720p,1080p",
            cancellationToken: cancellationToken
        );

        if (!result.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Failed to create video library for teacher {message.TeacherId}."
            );
        }

        var config = result.Value;

        library.ConfigureProviderCredentials(
            config.ExternalLibraryId,
            config.ApiKey,
            config.ReadOnlyApiKey,
            config.pullZoneProviderId
        );

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new WorkspaceVideoProviderCredentialsConfigured(library.Id);
    }
}

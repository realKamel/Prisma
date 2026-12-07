using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Features.Teachers.Messages;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.VideoLibrarySpecs;

namespace Prisma.Application.Features.Teachers.EventHandlers;

public static class WorkspaceVideoProviderCredentialsConfiguredHandler
{
    public static async Task Handle(
        WorkspaceVideoProviderCredentialsConfigured message,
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
            new VideoLibraryById(message.LibraryInternalId),
            cancellationToken
        );

        if (library is null)
        {
            throw new InvalidOperationException(
                $"Video library not found for teacher {message.LibraryInternalId}."
            );
        }

        if (library.Status.IsReady)
        {
            return;
        }

        if (!library.ProviderLibraryId.HasValue)
        {
            throw new InvalidOperationException(
                "library.ProviderLibraryId is null while provisioning teacher video library with external provider"
            );
        }

        var webhookResult = await videoLibraryService.ConfigureWebhookAsync(
            library.ProviderLibraryId.Value,
            cancellationToken
        );

        if (!webhookResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Failed to configure webhook for workspace/teacher {message.LibraryInternalId}"
            );
        }

        if (!library.PullZoneProviderId.HasValue)
        {
            throw new InvalidOperationException(
                "library.PullZoneProviderId is null while provisioning teacher video library with external provider"
            );
        }

        var tokenAuthResult = await videoLibraryService.EnablePullZoneTokenAuthAsync(
            library.PullZoneProviderId.Value,
            cancellationToken
        );

        if (!tokenAuthResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Failed to enable token auth for workspace/teacher {message.LibraryInternalId}"
            );
        }

        var cdnHostnameResult = await videoLibraryService.GetCdnHostnameAsync(
            library.PullZoneProviderId.Value,
            cancellationToken
        );

        if (!cdnHostnameResult.IsSuccess)
        {
            throw new InvalidOperationException(
                $"Failed to read the CDN hostname for workspace/teacher {message.LibraryInternalId}"
            );
        }

        library.ConfigureExternalProvider(cdnHostnameResult.Value, tokenAuthResult.Value);

        library.MarkAsActive();

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using ZiggyCreatures.Caching.Fusion;

namespace Prisma.API.Features.Webhooks;

public static class BunnyWebhookHelper
{
    internal static readonly FusionCacheEntryOptions LibraryCacheOptions = new()
    {
        Duration = TimeSpan.FromHours(1),
    };

    internal static async Task<CachedLibrary?> GetLibraryAsync(
        IReadonlyAppDbContext appDbContext,
        IFusionCache cache,
        long providerLibraryId,
        CancellationToken cancellationToken
    )
    {
        var cacheKey =
            $"bunny:library:{providerLibraryId.ToString("G", CultureInfo.InvariantCulture)}";

        var cached = await cache.TryGetAsync<CachedLibrary>(cacheKey, token: cancellationToken);

        if (cached.HasValue)
        {
            return cached.Value;
        }

        // Only positive lookups are cached: an unknown library may still be provisioning and
        // must not stay rejected for the lifetime of the entry.
        var library = await appDbContext
            .Entity<VideoLibrary, int>()
            .Where(x => x.ProviderLibraryId == providerLibraryId)
            .Select(x => new CachedLibrary(x.ProviderLibraryId, x.ReadOnlyApiKey))
            .FirstOrDefaultAsync(cancellationToken);

        if (library is not null)
        {
            await cache.SetAsync(
                cacheKey,
                library,
                LibraryCacheOptions,
                tags: ["bunny:library", cacheKey],
                token: cancellationToken
            );
        }

        return library;
    }
}

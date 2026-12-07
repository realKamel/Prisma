using Ardalis.Result;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;

namespace Prisma.Application.Abstractions.VideoServices;

/// <summary>
/// Provides operations for creating and configuring video libraries through the external streaming provider.
/// </summary>
public interface IVideoLibraryService
{
    /// <summary>
    /// Creates a video library on the external provider and returns its identifiers and credentials.
    /// </summary>
    /// <param name="name">The display name of the video library.</param>
    /// <param name="encodingTier">
    /// The encoding tier to apply. <see cref="EncodingTier.Free"/> selects the provider's free tier;
    /// other values select the premium tier.
    /// </param>
    /// <param name="enabledResolutions">
    /// A comma-separated list of enabled video resolutions (e.g. <c>480p,720p,1080p</c>).
    /// </param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful result containing the provider library ID, API credentials, and Pull Zone ID;
    /// otherwise, a failed result describing the provider operation failure.
    /// </returns>
    Task<Result<VideoLibraryCreateResult>> CreateLibraryAsync(
        string name,
        EncodingTier encodingTier,
        string enabledResolutions,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Configures the webhook URL for an existing video library.
    /// The URL is obtained from <c>BunnyDotNetOptions.LibraryStreamWebhookUrl</c>
    /// and must be an absolute HTTPS URL.
    /// </summary>
    /// <param name="providerLibraryId">The external provider's video library ID. Must be greater than zero.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful result if the webhook is configured; otherwise, a failed result describing the provider operation failure.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="providerLibraryId"/> is zero or negative.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the configured webhook URL is missing, is not an absolute URL, or does not use HTTPS.
    /// </exception>
    Task<Result> ConfigureWebhookAsync(
        long providerLibraryId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the system CDN hostname associated with a provider Pull Zone.
    /// </summary>
    /// <param name="pullZoneId">The external provider's Pull Zone ID. Must be greater than zero.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful result containing the CDN hostname; otherwise, a failed result describing the provider operation failure.
    /// </returns>
    Task<Result<string>> GetCdnHostnameAsync(
        long pullZoneId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Enables token authentication on a provider Pull Zone and returns the security key used to sign playback URLs.
    /// </summary>
    /// <remarks>
    /// Calls the provider's Update Pull Zone endpoint (<c>POST /pullzone/{id}</c>) with
    /// <c>ZoneSecurityEnabled</c> set to <c>true</c>, then reads <c>ZoneSecurityKey</c> from the response.
    /// Once enabled, requests to the Pull Zone without a valid token are rejected.
    /// The returned key is a secret. Store it securely, and don't expose it to clients or logs.
    /// </remarks>
    /// <param name="pullZoneId">The external provider's Pull Zone ID. Must be greater than zero.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful result containing the Pull Zone token security key; otherwise, a failed result
    /// describing the provider operation failure (for example, an invalid ID, an authentication
    /// failure, or an API error).
    /// </returns>
    Task<Result<string>> EnablePullZoneTokenAuthAsync(
        long pullZoneId,
        CancellationToken cancellationToken = default
    );
}

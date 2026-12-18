using System.Globalization;
using Ardalis.Result;
using Microsoft.Extensions.Options;
using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Common.Options;
using Prisma.Infrastructure.ExternalServices.BunnyApi;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core.AddVideoLibrary;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core.PullZoneApi.UpdatePullZone;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core.UpdateVideoLibrary;
using Prisma.Infrastructure.Helpers;
using Refit;
using EncodingTier = Prisma.Domain.Aggregates.VideoLibraryAggregate.EncodingTier;

namespace Prisma.Infrastructure.VideoStreamingAndStorage;

public sealed class VideoLibraryService(
    IBunnyCoreVideoLibraryApi api,
    IBunnyCorePullZoneApi pullZoneApi,
    IOptions<BunnyDotNetOptions> bunnyOptions,
    IOptions<ApplicationUrlsOptions> appUrls
) : IVideoLibraryService
{
    /// <summary>
    /// Creates a new video library on the external provider (Bunny).
    /// </summary>
    /// <remarks>
    /// Behavior:
    /// <list type="bullet">
    ///   <item>Maps <see cref="EncodingTier.Free"/> to the provider's free tier; any other value maps to premium.</item>
    ///   <item>Sends the request with <c>AllowDirectPlay = false</c>.</item>
    ///   <item>Validates that the provider returned non-empty <c>ApiKey</c> and <c>ReadOnlyApiKey</c>; throws <see cref="ArgumentException"/> otherwise.</item>
    ///   <item>Catches <see cref="HttpRequestException"/> and converts it to a failed <see cref="Result{VideoLibraryCreateResult}"/>.</item>
    /// </list>
    /// </remarks>
    /// <param name="name">The display name of the video library.</param>
    /// <param name="encodingTier">The encoding tier to request from the provider.</param>
    /// <param name="enabledResolutions">The provider-formatted list of enabled resolutions.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful result containing the provider library ID, API keys, and webhook URL,
    /// or a failed result when the HTTP request fails.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the provider response is missing <c>ApiKey</c> or <c>ReadOnlyApiKey</c>.
    /// </exception>
    /// <exception cref="HttpRequestException">
    /// Caught and translated into a failed <see cref="Result{VideoLibraryCreateResult}"/>; not rethrown.
    /// </exception>
    public async Task<Result<VideoLibraryCreateResult>> CreateLibraryAsync(
        string name,
        EncodingTier encodingTier,
        string enabledResolutions,
        CancellationToken cancellationToken = default
    )
    {
        ExternalServices.BunnyApi.Core.AddVideoLibrary.EncodingTier? mappedEncodingTier =
            encodingTier == EncodingTier.Free
                ? ExternalServices.BunnyApi.Core.AddVideoLibrary.EncodingTier.Free
                : ExternalServices.BunnyApi.Core.AddVideoLibrary.EncodingTier.Premium;

        var request = new AddVideoLibraryRequest
        {
            Name = name,
            EncodingTier = mappedEncodingTier,
            EnabledResolutions = enabledResolutions,
            AllowDirectPlay = false,
        };

        try
        {
            var result = await api.AddVideoLibrary(request, cancellationToken);

            ArgumentException.ThrowIfNullOrWhiteSpace(result.ApiKey);
            ArgumentException.ThrowIfNullOrWhiteSpace(result.ReadOnlyApiKey);

            return new VideoLibraryCreateResult(
                result.Id,
                result.ApiKey,
                result.ReadOnlyApiKey,
                result.PullZoneId
            );
        }
        catch (ApiException ex)
        {
            return ex.ToResult<VideoLibraryCreateResult>("Video Library");
        }
        catch (HttpRequestException httpRequestException)
        {
            return httpRequestException.ToResult<VideoLibraryCreateResult>("Video Library");
        }
    }

    /// <summary>
    /// Configures the webhook URL on an existing provider video library.
    /// </summary>
    /// <remarks>
    /// The webhook URL is sourced from <c>BunnyDotNetOptions.LibraryStreamWebhookUrl</c>.
    /// It must be an absolute, HTTPS URL; otherwise an <see cref="ArgumentException"/> is thrown.
    /// <see cref="HttpRequestException"/> raised by the provider is translated into a failed <see cref="Result"/>.
    /// </remarks>
    /// <param name="providerLibraryId">The provider's video library identifier. Must be greater than zero.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A successful <see cref="Result"/> when the webhook update succeeds,
    /// or a failed result when the HTTP request fails.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="providerLibraryId"/> is zero or negative.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the injected <see cref="IOptions{BunnyDotNetOptions}"/> is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the configured webhook URL is missing, not absolute, or not HTTPS.
    /// </exception>
    public async Task<Result> ConfigureWebhookAsync(
        long providerLibraryId,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(providerLibraryId);

        // validate the composed URL, not the raw path fragment.
        // Backend(path) returns Uri already (see ApplicationUrlsOptions)
        // the factory throws if the composition is invalid. We only need to assert the scheme.

        //a fallback till figuring out what happens
        var endpoint =
            bunnyOptions.Value?.LibraryStreamWebhookPath ?? "/api/v1/webhooks/bunny/stream";

        var url = appUrls.Value.Backend(
            endpoint,
            providerLibraryId.ToString("G", CultureInfo.InvariantCulture)
        );

        // http/Https both parse as valid absolute URIs. A webhook must be https.
        if (url.Scheme != Uri.UriSchemeHttps)
        {
            throw new ArgumentException(
                $"Webhook URL must use HTTPS. Got: {url.AbsoluteUri}",
                nameof(bunnyOptions)
            );
        }

        var request = new UpdateVideoLibraryRequest
        {
            // AbsoluteUri, not ToString() — ToString() is display-oriented and may
            // un-escape chars, producing an invalid URL on the wire.
            WebhookUrl = url.AbsoluteUri,
        };

        try
        {
            await api.UpdateVideoLibrary(providerLibraryId, request, cancellationToken);
            return Result.Success();
        }
        catch (ApiException ex)
        {
            return ex.ToResult("Video Library Webhook");
        }
        catch (HttpRequestException ex)
        {
            return ex.ToResult("Video Library Webhook");
        }
    }

    public async Task<Result<string>> GetCdnHostnameAsync(
        long pullZoneId,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pullZoneId);

        try
        {
            var response = await pullZoneApi.GetPullZoneAsync(
                pullZoneId,
                cancellationToken: cancellationToken
            );

            var hostname = response.Hostnames?.FirstOrDefault(x => x.IsSystemHostname)?.Value;

            return string.IsNullOrWhiteSpace(hostname)
                ? Result<string>.Error("System CDN hostname was not found.")
                : Result<string>.Success(hostname);
        }
        catch (ApiException ex)
        {
            return ex.ToResult<string>("Pull Zone CDN configuration");
        }
        catch (HttpRequestException ex)
        {
            return ex.ToResult<string>("Pull Zone CDN configuration");
        }
    }

    public async Task<Result<string>> EnablePullZoneTokenAuthAsync(
        long pullZoneId,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pullZoneId);

        try
        {
            var response = await pullZoneApi.UpdatePullZoneAsync(
                pullZoneId,
                new UpdatePullZoneRequest(ZoneSecurityEnabled: true),
                cancellationToken
            );

            return string.IsNullOrWhiteSpace(response.ZoneSecurityKey)
                ? Result<string>.Error("Token auth key was not returned by the provider.")
                : Result<string>.Success(response.ZoneSecurityKey);
        }
        catch (ApiException ex)
        {
            return ex.ToResult<string>("Pull Zone Token Auth");
        }
        catch (HttpRequestException ex)
        {
            return ex.ToResult<string>("Pull Zone Token Auth");
        }
    }
}

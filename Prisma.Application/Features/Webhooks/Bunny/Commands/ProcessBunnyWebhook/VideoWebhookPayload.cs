using System.Text.Json.Serialization;

namespace Prisma.Application.Features.Webhooks.Bunny.Commands.ProcessBunnyWebhook;

/// <summary>
/// Represents a video webhook callback payload.
/// </summary>
public sealed record VideoWebhookPayload
{
    /// <summary>
    /// Indicates whether this is a live stream webhook (<c>false</c> for video webhooks).
    /// </summary>
    [JsonPropertyName("IsLiveStreamWebhook")]
    public bool IsLiveStreamWebhook { get; init; }

    /// <summary>
    /// The ID of the video library.
    /// </summary>
    [JsonPropertyName("VideoLibraryId")]
    public long VideoLibraryId { get; init; }

    /// <summary>
    /// The ID (GUID) of the video.
    /// </summary>
    [JsonPropertyName("VideoGuid")]
    public Guid VideoGuid { get; init; }

    /// <summary>
    /// The numeric status code of the event. See <see cref="VideoWebhookStatus"/>.
    /// </summary>
    [JsonPropertyName("Status")]
    public VideoWebhookStatus Status { get; init; }

    /// <summary>
    /// A unique ID for the event. Stays the same across duplicate deliveries; use it to deduplicate events.
    /// </summary>
    [JsonPropertyName("EventId")]
    public Guid EventId { get; init; }

    /// <summary>
    /// The UTC timestamp when the event occurred (not delivery time).
    /// Deliveries can arrive out of order; use this to order events per video.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Extra detail for statuses that provide one (such as <see cref="VideoWebhookStatus.SmartGenerationFailed"/>,
    /// where it names the failed feature: Title, Description, Chapters, or Moments).
    /// Omitted when not applicable.
    /// </summary>
    [JsonPropertyName("Reason")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Reason { get; init; }
}

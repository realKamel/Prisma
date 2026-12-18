using System.Text.Json.Serialization;

namespace Prisma.Infrastructure.ExternalServices.BunnyApi.Core.PullZoneApi.UpdatePullZone;

public sealed record UpdatePullZoneRequest(
    // Origin URL the Pull Zone fetches content from.
    [property: JsonPropertyName("OriginUrl")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string? OriginUrl = null,
    // Referrer hostnames allowed to access the zone. Empty allows all.
    [property: JsonPropertyName("AllowedReferrers")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string[]? AllowedReferrers = null,
    // Referrer hostnames blocked from accessing the zone.
    [property: JsonPropertyName("BlockedReferrers")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string[]? BlockedReferrers = null,
    // IPs blocked from accessing the zone. Empty allows all.
    [property: JsonPropertyName("BlockedIps")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        string[]? BlockedIps = null,
    // Blocks requests that have no Referer header.
    [property: JsonPropertyName("BlockNoneReferrer")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? BlockNoneReferrer = null,
    // Enables token authentication for the zone.
    [property: JsonPropertyName("ZoneSecurityEnabled")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? ZoneSecurityEnabled = null,
    // Enables IP validation for token authentication.
    [property: JsonPropertyName("ZoneSecurityIncludeHashRemoteIP")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? ZoneSecurityIncludeHashRemoteIP = null,
    // Ignores query strings when serving cached objects.
    [property: JsonPropertyName("IgnoreQueryStrings")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? IgnoreQueryStrings = null,
    // Monthly bandwidth limit in bytes.
    [property: JsonPropertyName("MonthlyBandwidthLimit")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        long? MonthlyBandwidthLimit = null,
    // Enables logging for the zone.
    [property: JsonPropertyName("EnableLogging")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? EnableLogging = null,
    // Enables the origin shield.
    [property: JsonPropertyName("EnableOriginShield")]
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        bool? EnableOriginShield = null
);

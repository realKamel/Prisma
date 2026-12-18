using System.Text.Json.Serialization;

namespace Prisma.Infrastructure.ExternalServices.BunnyApi.Core.PullZoneApi.UpdatePullZone;

public sealed record UpdatePullZoneRequestResponse(
    // Unique ID of the Pull Zone.
    [property: JsonPropertyName("Id")] long Id,
    // Name of the Pull Zone.
    [property: JsonPropertyName("Name")] string Name,
    // Origin URL the zone fetches content from.
    [property: JsonPropertyName("OriginUrl")] string? OriginUrl,
    // False if resource limits were reached or the account ran out of funds.
    [property: JsonPropertyName("Enabled")] bool Enabled,
    // Whether the zone is suspended.
    [property: JsonPropertyName("Suspended")] bool Suspended,
    // Referrer hostnames allowed to access the zone.
    [property: JsonPropertyName("AllowedReferrers")] string[]? AllowedReferrers,
    // Referrer hostnames blocked from the zone.
    [property: JsonPropertyName("BlockedReferrers")] string[]? BlockedReferrers,
    // IPs blocked from the zone.
    [property: JsonPropertyName("BlockedIps")] string[]? BlockedIps,
    // Whether token authentication is enabled.
    [property: JsonPropertyName("ZoneSecurityEnabled")] bool ZoneSecurityEnabled,
    // Secret key used to sign token authentication URLs.
    [property: JsonPropertyName("ZoneSecurityKey")] string? ZoneSecurityKey,
    // Whether token authentication validates the IP.
    [property: JsonPropertyName(
        "ZoneSecurityIncludeHashRemoteIP"
    )] bool ZoneSecurityIncludeHashRemoteIP,
    // Whether query strings are ignored for caching.
    [property: JsonPropertyName("IgnoreQueryStrings")] bool IgnoreQueryStrings,
    // Monthly bandwidth limit in bytes.
    [property: JsonPropertyName("MonthlyBandwidthLimit")] long MonthlyBandwidthLimit,
    // Bandwidth used this month, in bytes.
    [property: JsonPropertyName("MonthlyBandwidthUsed")] long MonthlyBandwidthUsed,
    // Whether logging is enabled.
    [property: JsonPropertyName("EnableLogging")] bool EnableLogging,
    // Whether the origin shield is enabled.
    [property: JsonPropertyName("EnableOriginShield")] bool EnableOriginShield
);

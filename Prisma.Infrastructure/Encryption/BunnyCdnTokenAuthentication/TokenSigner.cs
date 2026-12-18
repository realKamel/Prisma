using System.Buffers;
using System.Collections.Frozen;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace Prisma.Infrastructure.Encryption.BunnyCdnTokenAuthentication;

/// <summary>
/// https://support.bunnycdn.com/hc/en-us/articles/360016055099-How-to-sign-URLs-for-BunnyCDN-Token-Authentication <br />
/// URL Token Authentication allows you to generate secure URLs that expire after the set timestamp and are only accessible<br />
/// using a token generated using a secret key and an expiry timestamp.
/// </summary>
public static class TokenSigner
{
    private const int HmacSha256Length = 32;

    // Signing messages and keys are small, so they are hashed straight from the stack;
    // anything above this size is rented from the shared pool instead.
    private const int MaxStackBufferSize = 512;

    /// <summary>
    /// Query parameters owned by the signing scheme. Values supplied on the URL are dropped so a
    /// URL can never smuggle in its own token, expiry or restrictions.
    /// </summary>
    private static readonly string[] SignerParameters =
    [
        "token",
        "expires",
        "token_path",
        "token_countries",
        "token_countries_blocked",
        "token_referer",
        "token_ignore_params",
        "limit",
    ];

    /// <summary>
    /// Parameters that stay part of the signature when <see cref="TokenConfig.IgnoreParams"/> is set.
    /// </summary>
    private static readonly FrozenSet<string> AlwaysSignedParameters = new[]
    {
        "token_path",
        "token_countries",
        "token_countries_blocked",
        "token_referer",
    }.ToFrozenSet(StringComparer.Ordinal);

    public static string SignUrl(Action<TokenConfig> configFunc)
    {
        ArgumentNullException.ThrowIfNull(configFunc);

        var config = new TokenConfig();
        configFunc(config);
        TokenConfigValidator.EnsureValid(config);

        var uri = ParseUrl(config.Url);

        var queryParams = ParseQueryString(uri.Query);

        RemoveSignerParameters(queryParams);

        if (config.IsDirectory && queryParams.Count > 0)
            throw new ArgumentException(
                "Directory tokens do not support URL query parameters.",
                nameof(configFunc)
            );

        var expires = config.ExpiresAt.ToUnixTimestamp();

        ApplyRestrictions(config, queryParams);

        var parameters = GetSignedParameters(queryParams, config.IgnoreParams, config.TokenPath);
        var signaturePath = config.HasTokenPath ? config.TokenPath : uri.AbsolutePath;

        ReadOnlySpan<byte> ipBytes = string.IsNullOrEmpty(config.UserIp)
            ? []
            : GetUserIpBytes(config.UserIp);

        var signature = CreateSignature(
            config.SecurityKey,
            signaturePath,
            expires,
            ipBytes,
            parameters
        );
        var token = ipBytes.IsEmpty ? $"HS256-{signature}" : $"HS256-1-{signature}";

        var baseUrl = uri.GetLeftPart(UriPartial.Authority);

        var tail = BuildEncodedParameters(parameters);

        return config.IsDirectory
            ? $"{baseUrl}/bcdn_token={token}{tail}&expires={expires}{uri.AbsolutePath}"
            : $"{baseUrl}{uri.AbsolutePath}?token={token}{tail}&expires={expires}";
    }

    public static string SignUrl(string securityKey, string url, DateTimeOffset expireAt) =>
        SignUrl(t =>
        {
            t.Url = url;
            t.SecurityKey = securityKey;
            t.ExpiresAt = expireAt;
        });

    public static string SignUrl(
        string securityKey,
        string url,
        DateTimeOffset expireAt,
        string ipAddress
    ) =>
        SignUrl(t =>
        {
            t.Url = url;
            t.SecurityKey = securityKey;
            t.ExpiresAt = expireAt;
            t.UserIp = ipAddress;
        });

    public static string SignUrl(
        string securityKey,
        string url,
        TimeSpan fromUtcNow,
        string ipAddress
    ) => SignUrl(securityKey, url, DateTimeOffset.UtcNow.Add(fromUtcNow), ipAddress);

    public static string SignUrl(
        string securityKey,
        Uri url,
        DateTimeOffset expireAt,
        string ipAddress
    )
    {
        ArgumentNullException.ThrowIfNull(url);

        return SignUrl(securityKey, url.ToString(), expireAt, ipAddress);
    }

    /// <summary>
    /// Hashes <c>signature_path + expires + user_ip + signing_data</c> into a base64url HMAC-SHA256
    /// signature. The message is written into one buffer instead of being concatenated as a string.
    /// </summary>
    private static string CreateSignature(
        string securityKey,
        string signaturePath,
        string expires,
        ReadOnlySpan<byte> ipBytes,
        SortedDictionary<string, string> parameters
    )
    {
        var messageLength =
            Encoding.UTF8.GetByteCount(signaturePath) + expires.Length + ipBytes.Length;

        var isFirst = true;
        foreach (var (name, value) in parameters)
        {
            if (!isFirst)
                messageLength++;

            messageLength +=
                Encoding.UTF8.GetByteCount(name) + 1 + Encoding.UTF8.GetByteCount(value);
            isFirst = false;
        }

        byte[]? rentedMessage = null;
        Span<byte> message =
            messageLength <= MaxStackBufferSize
                ? stackalloc byte[MaxStackBufferSize]
                : (rentedMessage = ArrayPool<byte>.Shared.Rent(messageLength));

        try
        {
            var written = Encoding.UTF8.GetBytes(signaturePath, message);
            written += Encoding.UTF8.GetBytes(expires, message[written..]);

            ipBytes.CopyTo(message[written..]);
            written += ipBytes.Length;

            isFirst = true;
            foreach (var (name, value) in parameters)
            {
                if (!isFirst)
                    message[written++] = (byte)'&';

                written += Encoding.UTF8.GetBytes(name, message[written..]);
                message[written++] = (byte)'=';

                written += Encoding.UTF8.GetBytes(value, message[written..]);
                isFirst = false;
            }

            return HmacSha256Base64Url(securityKey, message[..written]);
        }
        finally
        {
            if (rentedMessage is not null)
                ArrayPool<byte>.Shared.Return(rentedMessage);
        }
    }

    private static string HmacSha256Base64Url(string key, ReadOnlySpan<byte> message)
    {
        Span<byte> hash = stackalloc byte[HmacSha256Length];
        var keyLength = Encoding.UTF8.GetByteCount(key);

        byte[]? rentedKey = null;
        Span<byte> keyBytes =
            keyLength <= MaxStackBufferSize
                ? stackalloc byte[MaxStackBufferSize]
                : (rentedKey = ArrayPool<byte>.Shared.Rent(keyLength));

        keyBytes = keyBytes[..keyLength];

        try
        {
            Encoding.UTF8.GetBytes(key, keyBytes);
            HMACSHA256.HashData(keyBytes, message, hash);
        }
        finally
        {
            // Never leave the security key behind in stack memory or a shared pool buffer.
            CryptographicOperations.ZeroMemory(keyBytes);

            if (rentedKey is not null)
                ArrayPool<byte>.Shared.Return(rentedKey);
        }

        return Base64UrlNopad(hash);
    }

    private static string Base64UrlNopad(ReadOnlySpan<byte> bytes)
    {
        Span<char> buffer = stackalloc char[44];
        Convert.TryToBase64Chars(bytes, buffer, out var written);

        while (written > 0 && buffer[written - 1] == '=')
            written--;

        for (var i = 0; i < written; i++)
        {
            ref var c = ref buffer[i];
            if (c == '+')
                c = '-';
            else if (c == '/')
                c = '_';
        }

        return new string(buffer[..written]);
    }

    private static byte[] GetUserIpBytes(string userIp)
    {
        if (!IPAddress.TryParse(userIp, out var addr))
            throw new ArgumentException(
                $"UserIp '{userIp}' is not a valid IP address.",
                nameof(userIp)
            );

        if (
            addr.AddressFamily != AddressFamily.InterNetwork
            && addr.AddressFamily != AddressFamily.InterNetworkV6
        )
            throw new ArgumentException(
                $"UserIp '{userIp}' has unsupported address family {addr.AddressFamily}.",
                nameof(userIp)
            );

        var bytes = addr.GetAddressBytes();

        // Mask IPv6 to the /64 prefix: keep the first 8 bytes (network
        // portion), zero the last 8 (interface identifier). IPv4 is left unchanged.
        if (bytes.Length == 16)
        {
            for (var i = 8; i < 16; i++)
                bytes[i] = 0;
        }

        return bytes;
    }

    private static Uri ParseUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            throw new ArgumentException("Url must be an absolute URI.", nameof(url));

        return uri;
    }

    private static void RemoveSignerParameters(Dictionary<string, string> queryParams)
    {
        foreach (var name in SignerParameters)
            queryParams.Remove(name);
    }

    private static void ApplyRestrictions(
        TokenConfig config,
        Dictionary<string, string> queryParams
    )
    {
        var countriesAllowed = string.Join(',', config.CountriesAllowed);
        if (countriesAllowed.Length > 0)
            queryParams["token_countries"] = countriesAllowed.ToUpperInvariant();

        var countriesBlocked = string.Join(',', config.CountriesBlocked);
        if (countriesBlocked.Length > 0)
            queryParams["token_countries_blocked"] = countriesBlocked.ToUpperInvariant();

        if (!string.IsNullOrEmpty(config.TokenReferer))
            queryParams["token_referer"] = config.TokenReferer;

        if (config.SpeedLimit > 0)
            queryParams["limit"] = config.SpeedLimit.ToString(CultureInfo.InvariantCulture);
    }

    private static SortedDictionary<string, string> GetSignedParameters(
        Dictionary<string, string> queryParams,
        bool ignoreParams,
        string tokenPath
    )
    {
        var signed = new SortedDictionary<string, string>(StringComparer.Ordinal);

        foreach (var (name, value) in queryParams)
        {
            if (!ignoreParams || AlwaysSignedParameters.Contains(name))
                signed[name] = value;
        }

        if (ignoreParams)
            signed["token_ignore_params"] = "true";

        if (!string.IsNullOrEmpty(tokenPath))
            signed["token_path"] = tokenPath;

        return signed;
    }

    /// <summary>
    /// Renders the signed parameters as URL query data (<c>&amp;name=value</c> pairs), URL-encoding
    /// only the values. Returns an empty string when there is nothing to append.
    /// </summary>
    private static string BuildEncodedParameters(SortedDictionary<string, string> parameters)
    {
        if (parameters.Count == 0)
            return "";

        var builder = new StringBuilder(parameters.Count * 16);

        foreach (var (name, value) in parameters)
            builder.Append('&').Append(name).Append('=').Append(Uri.EscapeDataString(value));

        return builder.ToString();
    }

    private static Dictionary<string, string> ParseQueryString(string query)
    {
        var queryParams = new Dictionary<string, string>(StringComparer.Ordinal);
        if (string.IsNullOrEmpty(query))
            return queryParams;

        var remaining = query.AsSpan(query[0] == '?' ? 1 : 0);

        while (!remaining.IsEmpty)
        {
            var separator = remaining.IndexOf('&');
            ReadOnlySpan<char> pair;

            if (separator < 0)
            {
                pair = remaining;
                remaining = default;
            }
            else
            {
                pair = remaining[..separator];
                remaining = remaining[(separator + 1)..];
            }

            if (pair.IsEmpty)
                continue;

            var equals = pair.IndexOf('=');
            var name =
                equals < 0 ? Uri.UnescapeDataString(pair) : Uri.UnescapeDataString(pair[..equals]);
            var value = equals < 0 ? "" : Uri.UnescapeDataString(pair[(equals + 1)..]);

            if (!queryParams.TryAdd(name, value))
                throw new ArgumentException(
                    $"Multi-valued query parameter '{name}' is not supported"
                );
        }

        return queryParams;
    }
}

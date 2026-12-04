using Microsoft.Extensions.Logging;

namespace Prisma.Infrastructure.DependenciesInjections;

public sealed partial class HttpLoggingHandler(ILogger<HttpLoggingHandler> logger)
    : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestBody = request.Content is null
            ? "[No Content]"
            : await request.Content.ReadAsStringAsync(cancellationToken);

        LogRequest(
            request.Method,
            request.RequestUri,
            request.Version,
            string.Join(
                "\n",
                request.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}") ?? []
            ),
            request.Content is null
                ? "[None]"
                : string.Join(
                    "\n",
                    request.Content.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}")
                ),
            requestBody
        );

        var response = await base.SendAsync(request, cancellationToken);

        var responseBody = response?.Content is null
            ? "[No Content]"
            : await response.Content.ReadAsStringAsync(cancellationToken);

        LogResponse(
            (int)response?.StatusCode,
            response.ReasonPhrase,
            response.Version,
            string.Join(
                "\n",
                response.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}") ?? []
            ),
            response.Content is null
                ? "[None]"
                : string.Join(
                    "\n",
                    response.Content.Headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value)}")
                ),
            responseBody
        );

        return response;
    }

    [LoggerMessage(
        LogLevel.Information,
        """
            ==================== HTTP REQUEST ====================
            Method: {Method}
            URL: {Url}
            Version: {Version}
            Headers:
            {Headers}
            Content Headers:
            {ContentHeaders}
            Body:
            {Body}
            ======================================================
            """
    )]
    private partial void LogRequest(
        HttpMethod? method,
        Uri? url,
        Version? version,
        string? headers,
        string? contentHeaders,
        string? body
    );

    [LoggerMessage(
        LogLevel.Information,
        """
            ==================== HTTP RESPONSE ===================
            Status: {StatusCode}
            Reason: {ReasonPhrase}
            Version: {Version}
            Headers:
            {Headers}
            Content Headers:
            {ContentHeaders}
            Body:
            {Body}
            ======================================================
            """
    )]
    private partial void LogResponse(
        int? statusCode,
        string? reasonPhrase,
        Version? version,
        string? headers,
        string? contentHeaders,
        string? body
    );
}

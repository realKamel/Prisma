using System.Globalization;
using System.Security.Claims;
using Ardalis.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ZiggyCreatures.Caching.Fusion;
using IResult = Ardalis.Result.IResult;

namespace Prisma.API.Filters;

[AttributeUsage(AttributeTargets.Method)]
public sealed class IdempotentAttribute() : TypeFilterAttribute(typeof(IdempotentFilter));

public sealed class IdempotentFilter(
    IFusionCacheProvider cacheProvider,
    ILogger<IdempotentFilter> logger,
    IHostEnvironment environment
) : IAsyncActionFilter
{
    private const string HeaderName = "X-Idempotency-Key";

    private readonly IFusionCache _cache = cacheProvider.GetCache("wasla_cache");

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next
    )
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);

        if (
            !context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var rawKey)
            || string.IsNullOrWhiteSpace(rawKey)
        )
        {
            logger.LogMissingHeader(HeaderName);

            context.Result = new BadRequestObjectResult(
                new { error = $"Missing required header: {HeaderName}" }
            );

            return;
        }

        var idempotencyKey = rawKey.ToString();

        var userId =
            context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.HttpContext.User.FindFirstValue("sub")
            ?? "anonymous";

        var endpoint = context.ActionDescriptor.Id;

        var cacheKey = $"idempotency:{userId}:{endpoint}:{idempotencyKey}";

        var cachingResult = await TryCaching(context, next, _cache, cacheKey, idempotencyKey);

        if (cachingResult is { IsCacheHit: true })
        {
            logger.LogCacheHit(idempotencyKey);

            context.Result = new ObjectResult(cachingResult.Body)
            {
                StatusCode = cachingResult.StatusCode,
            };
        }
    }

    private sealed record CachedResponse
    {
        public int StatusCode { get; init; }
        public object? Body { get; init; }
        public bool IsCacheHit { get; init; }
    }

    private async Task<CachedResponse?> TryCaching(
        ActionExecutingContext context,
        ActionExecutionDelegate next,
        IFusionCache cache,
        string cacheKey,
        string idempotencyKey
    )
    {
        var factoryExecuted = false;

        var cachingOptions = new FusionCacheEntryOptions
        {
            Duration = TimeSpan.FromHours(24),
            FactorySoftTimeout = environment.IsDevelopment()
                ? TimeSpan.FromMinutes(5)
                : TimeSpan.FromSeconds(10),
            FactoryHardTimeout = environment.IsDevelopment()
                ? TimeSpan.FromMinutes(10)
                : TimeSpan.FromMinutes(2),
        };

        return
            await cache.GetOrSetAsync<CachedResponse?>(
                cacheKey,
                async _ =>
                {
                    factoryExecuted = true;

                    logger.LogCacheMiss(idempotencyKey);

                    var executedContext = await next();

                    if (executedContext.Exception is not null && !executedContext.ExceptionHandled)
                    {
                        return null;
                    }

                    if (executedContext.Result is not ObjectResult objectResult)
                    {
                        return null;
                    }

                    var statusCode = objectResult.StatusCode ?? StatusCodes.Status200OK;

                    var shouldCache = statusCode is >= 200 and < 300;

                    if (objectResult.Value is IResult result)
                    {
                        shouldCache = result.Status is ResultStatus.Ok or ResultStatus.Created;
                    }

                    if (!shouldCache)
                    {
                        logger.LogBypassingCache(
                            idempotencyKey,
                            status: statusCode.ToString(CultureInfo.InvariantCulture)
                        );

                        return null;
                    }

                    logger.LogResponseCached(
                        idempotencyKey,
                        statusCode.ToString(CultureInfo.InvariantCulture)
                    );

                    return new CachedResponse
                    {
                        StatusCode = statusCode,
                        Body = objectResult.Value,
                    };
                },
                options: cachingOptions,
                token: context.HttpContext.RequestAborted
            )
                is { } response
            ? response with
            {
                IsCacheHit = !factoryExecuted,
            }
            : null;
    }
}

/// <summary>
/// Compile-time source-generated logging extensions for IdempotentFilter.
/// </summary>
internal static partial class IdempotentFilterLoggingExtensions
{
    [LoggerMessage(
        EventId = 3001,
        Level = LogLevel.Warning,
        Message = "Idempotency request rejected: Missing {HeaderName} header"
    )]
    public static partial void LogMissingHeader(this ILogger logger, string headerName);

    [LoggerMessage(
        EventId = 3002,
        Level = LogLevel.Information,
        Message = "Idempotency Cache MISS for key {Key}. Processing request..."
    )]
    public static partial void LogCacheMiss(this ILogger logger, string key);

    [LoggerMessage(
        EventId = 3003,
        Level = LogLevel.Information,
        Message = "Idempotency response cached successfully for key {Key} with status {Status}"
    )]
    public static partial void LogResponseCached(this ILogger logger, string key, string status);

    [LoggerMessage(
        EventId = 3004,
        Level = LogLevel.Information,
        Message = "Idempotency bypassing cache for key {Key} due to non-success status: {Status}"
    )]
    public static partial void LogBypassingCache(this ILogger logger, string key, string status);

    [LoggerMessage(
        EventId = 3005,
        Level = LogLevel.Information,
        Message = "Idempotency Cache HIT for key {Key}. Returning cached response"
    )]
    public static partial void LogCacheHit(this ILogger logger, string key);
}

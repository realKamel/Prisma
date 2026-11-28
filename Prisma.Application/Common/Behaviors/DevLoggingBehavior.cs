using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Prisma.Application.Common.Behaviors;

public sealed partial class DevLoggingBehavior<TRequest, TResponse>(
    ILogger<DevLoggingBehavior<TRequest, TResponse>> logger
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(next);

        var requestName = typeof(TRequest).Name;
        var requestId = Guid.CreateVersion7().ToString("N")[..8];

        // 1. Source-generated start log
        LogRequestStarting(logger, requestId, requestName, request);

        var startTimestamp = Stopwatch.GetTimestamp();

        try
        {
            var response = await next(cancellationToken);

            var elapsedMs = (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;

            // 2. Source-generated success log
            logger.LogRequestSuccess(requestId, requestName, elapsedMs);

            // 3. Source-generated slow request warning
            if (elapsedMs > 500)
            {
                logger.LogRequestSlow(requestId, requestName, elapsedMs);
            }

            return response;
        }
        catch (Exception ex)
        {
            var elapsedMs = (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;

            logger.LogRequestFailure(ex, requestId, requestName, elapsedMs, ex.Message);

            throw;
        }
    }

    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "[{RequestId}] Handling {RequestName} {@Request}"
    )]
    public static partial void LogRequestStarting(
        ILogger logger,
        string requestId,
        string requestName,
        object request
    );
}

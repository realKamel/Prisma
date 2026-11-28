using Microsoft.Extensions.Logging;

namespace Prisma.Application.Common.Behaviors;

/// <summary>
///  compile-time source-generated logging extensions.
/// </summary>
internal static partial class LoggingBehaviorExtensions
{
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "[{RequestId}] Handling {RequestName}"
    )]
    public static partial void LogRequestStarting(
        this ILogger logger,
        string requestId,
        string requestName
    );

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        Message = "[{RequestId}] Handled {RequestName} successfully in {ElapsedMs}ms"
    )]
    public static partial void LogRequestSuccess(
        this ILogger logger,
        string requestId,
        string requestName,
        long elapsedMs
    );

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Warning,
        Message = "[{RequestId}] PERFORMANCE WARNING: {RequestName} took {ElapsedMs}ms"
    )]
    public static partial void LogRequestSlow(
        this ILogger logger,
        string requestId,
        string requestName,
        long elapsedMs
    );

    [LoggerMessage(
        EventId = 1004,
        Level = LogLevel.Error,
        Message = "[{RequestId}] FAILED {RequestName} after {ElapsedMs}ms due to {ErrorMessage}"
    )]
    public static partial void LogRequestFailure(
        this ILogger logger,
        Exception ex,
        string requestId,
        string requestName,
        long elapsedMs,
        string errorMessage
    );
}

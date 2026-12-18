using System.Net;
using Ardalis.Result;
using Refit;

namespace Prisma.Infrastructure.Helpers;

public static class HttpToResultHelper
{
    public static Result ToResult(this HttpRequestException exception, string servicesName) =>
        FromStatusCode(exception?.StatusCode, servicesName);

    public static Result<T> ToResult<T>(this HttpRequestException exception, string servicesName) =>
        exception.ToResult(servicesName);

    public static Result ToResult(this ApiException exception, string servicesName)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return FromStatusCode(exception.StatusCode, servicesName);
    }

    public static Result<T> ToResult<T>(this ApiException exception, string servicesName) =>
        exception.ToResult(servicesName);

    private static Result FromStatusCode(HttpStatusCode? statusCode, string servicesName) =>
        statusCode switch
        {
            HttpStatusCode.BadRequest => Result.Invalid(
                new ValidationError($"The external request to {servicesName} was invalid.")
            ),

            HttpStatusCode.Unauthorized => Result.Unauthorized(),

            HttpStatusCode.Forbidden => Result.Forbidden(),

            HttpStatusCode.NotFound => Result.NotFound(),

            HttpStatusCode.TooManyRequests => Result.Unavailable(
                $"The {servicesName} rate limit was exceeded."
            ),

            HttpStatusCode.ServiceUnavailable
            or HttpStatusCode.BadGateway
            or HttpStatusCode.GatewayTimeout => Result.Unavailable(
                $"The {servicesName} is temporarily unavailable."
            ),

            _ => Result.Error($"The external request to {servicesName} failed."),
        };
}

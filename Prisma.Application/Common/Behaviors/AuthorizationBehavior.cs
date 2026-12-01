using System.Reflection;
using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Authorization;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Common.Constants;

namespace Prisma.Application.Common.Behaviors;

internal sealed class AuthorizationBehavior<TRequest, TResponse>(
    ICurrentUserService currentUser,
    IIdentityService identityService
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IAuthorizableRequest
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        ArgumentNullException.ThrowIfNull(next);

        bool requiresAuthorization =
            request.RequiredRoles?.Count > 0 || request.RequiredPermissions?.Count > 0;

        if (requiresAuthorization && !currentUser.UserId.HasValue)
        {
            return CreateFailure(nameof(Result.Unauthorized), "Must be logged in first.");
        }

        // 1. Check whether the user has an allowed role.
        if (
            request.RequiredRoles?.Count > 0
            && !currentUser.IsInAnyRole(request.RequiredRoles, cancellationToken)
        )
        {
            return CreateFailure(nameof(Result.Forbidden), "User does not have the required role.");
        }

        // 2. Only assistants need permission checks.
        if (
            currentUser.UserId.HasValue
            && request.RequiredPermissions?.Count > 0
            && currentUser.IsInRole(AppRoles.Assistant, cancellationToken)
        )
        {
            var hasPermissions = await identityService.HasPermissionsAsync(
                currentUser.UserId.Value,
                request.RequiredPermissions,
                cancellationToken
            );

            //TODO: we must check for equality as well
            if (!hasPermissions.IsSuccess)
            {
                return CreateFailure(
                    nameof(Result.Forbidden),
                    "Assistant does not have the required permissions."
                );
            }
        }
        else
        {
            return CreateFailure(
                nameof(Result.Forbidden),
                "User does not have the required permissions."
            );
        }

        return await next(cancellationToken);
    }

    private static TResponse CreateFailure(string methodName, string message)
    {
        Type responseType = typeof(TResponse);

        // Result<T>
        if (
            responseType.IsGenericType
            && responseType.GetGenericTypeDefinition() == typeof(Result<>)
        )
        {
            return (TResponse)InvokeResultFactory(responseType, methodName);
        }

        // Result
        if (responseType == typeof(Result))
        {
            return (TResponse)InvokeResultFactory(responseType, methodName);
        }

        throw new UnauthorizedAccessException(message);
    }

    private static object InvokeResultFactory(Type responseType, string methodName)
    {
        MethodInfo? factory = responseType
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(method =>
                method.Name == methodName && method.GetParameters().Length == 0
            );

        if (factory is null)
        {
            throw new InvalidOperationException(
                $"Factory method '{methodName}' was not found "
                    + $"on response type '{responseType.FullName}'."
            );
        }

        return factory.Invoke(null, null)!;
    }
}

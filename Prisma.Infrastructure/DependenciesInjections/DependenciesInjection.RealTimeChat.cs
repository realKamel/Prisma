using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Prisma.Application.Abstractions.Chatting;
using Prisma.Infrastructure.Chatting;
using Prisma.Infrastructure.Persistence;
using Prisma.Infrastructure.RealTime;

namespace Prisma.Infrastructure.DependenciesInjections;

public static partial class DependenciesInjection
{
    public static void AddSignalRWithConfiguration(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionStrings = configuration
            .GetSection(ConnectionStringsOptions.SectionName)
            .Get<ConnectionStringsOptions>();

        ArgumentNullException.ThrowIfNull(connectionStrings);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            connectionStrings.Valkey,
            nameof(connectionStrings.Valkey)
        );

        services
            .AddSignalR()
            .AddStackExchangeRedis(connectionStrings.Valkey)
            .AddJsonProtocol(options =>
            {
                // Mirror the MVC JSON options so a DTO looks the same over REST and over a
                // hub: enums travel as camelCase strings instead of protocol ordinals.
                options.PayloadSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
                );
            });

        services.AddSingleton<IUserIdProvider, AppUserIdProvider>();
        services.AddSingleton<IChatPresenceTracker, RedisChatPresenceTracker>();
        services.AddSingleton<IUnreadBadgeStore, RedisUnreadBadgeStore>();
    }
}

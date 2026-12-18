using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Prisma.Infrastructure.DependenciesInjections;

public static class HttpClientBuilderExtensions
{
    public static IHttpClientBuilder AddHttpDevelopmentLoggingMessageHandler<THandler>(
        this IHttpClientBuilder builder,
        IHostEnvironment environment
    )
        where THandler : DelegatingHandler
    {
        return environment.IsDevelopment() ? builder.AddHttpMessageHandler<THandler>() : builder;
    }
}

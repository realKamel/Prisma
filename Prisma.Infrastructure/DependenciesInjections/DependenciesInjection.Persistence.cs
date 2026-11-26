using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Abstractions.Services;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Repositories;
using Prisma.Infrastructure.Auth;
using Prisma.Infrastructure.Persistence;
using Prisma.Infrastructure.Persistence.Interceptors;
using Prisma.Infrastructure.Persistence.Repositories;
using Prisma.Infrastructure.Services.AttemptSecurityCounter;
using Prisma.Infrastructure.Services.DataSeeding;
using Wolverine.EntityFrameworkCore;

namespace Prisma.Infrastructure.DependenciesInjections;

public static partial class DependenciesInjection
{
    private static void AddPersistenceConfig(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment
    )
    {
        var connectionStrings = configuration
            .GetSection(ConnectionStringsOptions.SectionName)
            .Get<ConnectionStringsOptions>();

        ArgumentNullException.ThrowIfNull(connectionStrings);

        //interceptors
        services.AddSingleton<AuditInterceptor>();
        services.AddSingleton<AuditLogInterceptor>();
        // services.AddScoped<DomainEventDispatcherInterceptor>();

        services.AddDbContextWithWolverineIntegration<AppDbContext>(
            (serviceProvider, options) =>
            {
                options.UseNpgsql(
                    connectionStrings.DefaultSqlConnection,
                    npgSqlOptions =>
                    {
                        npgSqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorCodesToAdd: null
                        );
                        npgSqlOptions.UseVector();
                    }
                );

                options.AddInterceptors(
                    serviceProvider.GetRequiredService<AuditInterceptor>(),
                    serviceProvider.GetRequiredService<AuditLogInterceptor>()
                // serviceProvider.GetRequiredService<DomainEventDispatcherInterceptor>()
                );

                if (environment.IsDevelopment())
                {
                    options.EnableDetailedErrors();

                    // ONLY uncomment the line below when you actively need to see SQL parameter values
                    // to debug a specific query. NEVER leave it uncommented in Production.
                    options.EnableSensitiveDataLogging();
                }
            }
        );

        services
            .AddDataProtection()
            .SetApplicationName("Wasla")
            .PersistKeysToDbContext<AppDbContext>();

        services.AddScoped<IReadonlyAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped<IDataSeeder, DataSeeder>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAttemptSecurityCounter, AttemptSecurityCounter>();

        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        //Custom Repositories
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
    }
}

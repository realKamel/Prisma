using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Prisma.Application.Abstractions.Ai.QuestionAnswerGrader;
using Prisma.Application.Abstractions.Encryption;
using Prisma.Application.Abstractions.Services;
using Prisma.Domain.Interfaces;
using Prisma.Infrastructure.Ai.QuestionAnswerGrading;
using Prisma.Infrastructure.Encryption;
using Prisma.Infrastructure.Persistence;
using Prisma.Infrastructure.Services;
using Prisma.Infrastructure.Services.DataProtectionServices;

namespace Prisma.Infrastructure.DependenciesInjections;

public static partial class DependenciesInjection
{
    public static void AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment
    )
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(environment);

        services.AddPersistenceConfig(configuration, environment);
        services.AddHttpClient();
        services.AddInfrastructureHealthChecks(configuration);

        services.AddIdentityWithConfig(environment, configuration);

        services.AddEmailServices(configuration);

        services.AddSingleton<IPdfTextExtractor, PdfTextExtractor>();
        services.AddSingleton<IOpenAiExamExtractor, OpenAiExamExtractor>();
        services.AddSingleton<IExtractionJobQueue, ExtractionJobQueue>();

        services.AddPaymentServices(configuration);

        services.AddObjectStorageServices(configuration, environment);

        services.AddMuxStreaming(configuration);

        // services.AddHostedService<StorageBucketPolicyInitializer>();

        services.AddBackgroundJobsAndHangfireWithConfig(configuration);

        services.AddAiIntegrationServices(configuration);

        services.AddScoped<ISummarizationServices, SummarizationServices>();
        services.AddScoped<ITextEmbeddingProcessor, TextEmbeddingProcessor>();

        services.AddCacheServices(configuration);

        services.AddSingleton<ISecretCipher, SecretCipher>();
        services.AddBunnyServices(configuration, environment);
        services.AddSignalRWithConfiguration(configuration);
        services.AddFileScannerService(configuration);
        services.AddSingleton<IWebhookSignatureVerifier, BunnyWebhookSignatureVerifier>();
        services.AddAiDecisionModelClient(configuration, environment);
        services.AddScoped<IQuestionAnswerGrader, DecisionModelAnswerGrader>();
    }

    private static void AddInfrastructureHealthChecks(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionStrings = configuration
            .GetSection(ConnectionStringsOptions.SectionName)
            .Get<ConnectionStringsOptions>();

        ArgumentNullException.ThrowIfNull(connectionStrings);

        ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.DefaultSqlConnection);

        ArgumentException.ThrowIfNullOrWhiteSpace(connectionStrings.Valkey);

        services
            .AddHealthChecks()
            .AddNpgSql(
                connectionString: connectionStrings.DefaultSqlConnection,
                name: "PostgreSQL",
                tags: ["db", "sql", "postgresql", "ready"]
            )
            .AddRedis(connectionStrings.Valkey, name: "Valkey", tags: ["cache", "valkey", "ready"])
            .AddHangfire(
                setup =>
                {
                    setup.MaximumJobsFailed = 5; // Default to 5 if not configured
                    setup.MinimumAvailableServers = 1; // Default to 1
                },
                name: "hangfire",
                tags: ["jobs", "hangfire", "ready"]
            );
    }
}

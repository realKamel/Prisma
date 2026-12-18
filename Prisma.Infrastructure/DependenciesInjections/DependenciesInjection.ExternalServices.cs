using System.Text.Json;
using System.Text.Json.Serialization;
using ClamClient.Net.Configuration;
using ClamClient.Net.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Prisma.Application.Abstractions.Email;
using Prisma.Application.Abstractions.Security;
using Prisma.Application.Abstractions.Services;
using Prisma.Application.Abstractions.VideoServices;
using Prisma.Infrastructure.Email;
using Prisma.Infrastructure.ExternalServices.BunnyApi;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Core;
using Prisma.Infrastructure.ExternalServices.BunnyApi.Stream;
using Prisma.Infrastructure.ExternalServices.Jev;
using Prisma.Infrastructure.Services.Security;
using Prisma.Infrastructure.Services.StorageService;
using Prisma.Infrastructure.VideoStreamingAndStorage;
using Refit;
using Resend;
using ResendEmailSender = Prisma.Infrastructure.Email.ResendEmailSender;

namespace Prisma.Infrastructure.DependenciesInjections;

public static partial class DependenciesInjection
{
    private static void AddEmailServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.AddScoped<IEmailService, EmailService>();

        var resendOptions =
            configuration.GetSection(ResendOptions.SectionName).Get<ResendOptions>()
            ?? throw new InvalidOperationException("Resend configuration is missing.");

        ArgumentException.ThrowIfNullOrWhiteSpace(resendOptions.ApiKey);

        services
            .AddOptions<ResendOptions>()
            .Bind(configuration.GetSection(ResendOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<ResendClient>();

        services.Configure<ResendClientOptions>(options =>
        {
            options.ApiToken = resendOptions.ApiKey;
        });

        services.AddTransient<IResend, ResendClient>();

        services.AddTransient<IEmailSender, ResendEmailSender>();
    }

    private static void AddMuxStreaming(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Using IConfiguration (appsettings / environment variables)
        var isContainer =
            bool.TryParse(configuration["DOTNET_RUNNING_IN_CONTAINER"], out var value) && value;

        if (isContainer)
        {
            services.AddScoped<IVideoStorageService, MinioVideoStorageService>();
        }
        else
        {
            services.AddScoped<IVideoStorageService, MuxVideoStorageService>();
        }

        services.AddScoped<IMuxTokenService, MuxTokenService>();
    }

    private static void AddBunnyServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment hostEnvironment
    )
    {
        var bunnyOptions = configuration
            .GetSection(BunnyDotNetOptions.SectionName)
            .Get<BunnyDotNetOptions>();

        services
            .AddOptions<BunnyDotNetOptions>()
            .Bind(configuration.GetSection(BunnyDotNetOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        ArgumentNullException.ThrowIfNull(bunnyOptions);
        ArgumentException.ThrowIfNullOrWhiteSpace(bunnyOptions.ApiKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(bunnyOptions.CoreBaseUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(bunnyOptions.StreamBaseUrl);

        if (hostEnvironment.IsDevelopment())
        {
            services.AddTransient<HttpLoggingHandler>();
        }

        // Bunny treats explicit JSON nulls as values to write; omit unset members instead.
        var bunnyRefitSettings = new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(
                new JsonSerializerOptions(JsonSerializerDefaults.Web)
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                }
            ),
        };

        // IBunnyCoreVideoLibraryApi

        services
            .AddRefitClient<IBunnyCoreVideoLibraryApi>(bunnyRefitSettings)
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(bunnyOptions.CoreBaseUrl);
                c.DefaultRequestHeaders.Add("AccessKey", bunnyOptions.ApiKey);
            })
            .AddHttpDevelopmentLoggingMessageHandler<HttpLoggingHandler>(hostEnvironment)
            .AddStandardResilienceHandler();

        //IBunnyStreamVideosApi
        services
            .AddRefitClient<IBunnyStreamVideosApi>()
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(bunnyOptions.StreamBaseUrl);
            })
            .AddHttpDevelopmentLoggingMessageHandler<HttpLoggingHandler>(hostEnvironment)
            .AddStandardResilienceHandler();

        // IBunnyCorePullZoneApi
        services
            .AddRefitClient<IBunnyCorePullZoneApi>(bunnyRefitSettings)
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = new Uri(bunnyOptions.CoreBaseUrl);
                c.DefaultRequestHeaders.Add("AccessKey", bunnyOptions.ApiKey);
            })
            .AddHttpDevelopmentLoggingMessageHandler<HttpLoggingHandler>(hostEnvironment)
            .AddStandardResilienceHandler();

        services.AddScoped<IVideoStreamServices, VideoStreamServices>();
        services.AddScoped<IVideoLibraryService, VideoLibraryService>();
    }

    private static void AddFileScannerService(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var clamAvOptions = configuration
            .GetSection(ClamAvOptions.SectionName)
            .Get<ClamAvOptions>();

        ArgumentNullException.ThrowIfNull(clamAvOptions);
        ArgumentException.ThrowIfNullOrWhiteSpace(clamAvOptions.Host);

        services.Configure<ClamAvOptions>(configuration.GetSection(ClamAvOptions.SectionName));

        services.AddClamClient(options =>
        {
            options.Endpoint = ClamEndpoint.Tcp(clamAvOptions.Host, clamAvOptions.Port);
            options.Timeout = clamAvOptions.Timeout;
            options.MaxStreamSize = clamAvOptions.MaxFileSizeInBytes;
        });

        services.AddScoped<IFileScanner, ClamAvFileScanner>();
    }

    private static void AddAiDecisionModelClient(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment hostEnvironment
    )
    {
        var decisionModelOptions = configuration
            .GetSection(DecisionModelOptions.SectionName)
            .Get<DecisionModelOptions>();

        services
            .AddOptions<DecisionModelOptions>()
            .Bind(configuration.GetSection(DecisionModelOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        ArgumentNullException.ThrowIfNull(decisionModelOptions);
        ArgumentNullException.ThrowIfNull(decisionModelOptions.BaseUrl);
        ArgumentException.ThrowIfNullOrWhiteSpace(decisionModelOptions.ApiToken);

        var refitSettings = new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(
                new JsonSerializerOptions(JsonSerializerDefaults.Web)
                {
                    Converters = { new JsonStringEnumConverter() },
                }
            ),
        };

        //IDecisionModelClient
        services
            .AddRefitClient<IDecisionModelClient>(refitSettings)
            .ConfigureHttpClient(c =>
            {
                c.BaseAddress = decisionModelOptions.BaseUrl;
                c.DefaultRequestHeaders.Add(
                    "Authorization",
                    $"Bearer {decisionModelOptions.ApiToken}"
                );
            })
            .AddHttpDevelopmentLoggingMessageHandler<HttpLoggingHandler>(hostEnvironment)
            .AddStandardResilienceHandler();
    }
}

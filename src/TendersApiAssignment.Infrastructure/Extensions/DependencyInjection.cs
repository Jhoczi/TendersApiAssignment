using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using TendersApiAssignment.Application.Interfaces;
using TendersApiAssignment.Infrastructure.External.TendersGuru;
using TendersApiAssignment.Infrastructure.HealthChecks;
using TendersApiAssignment.Infrastructure.Persistence;
using TendersApiAssignment.Infrastructure.Services.ImportService;
using TendersApiAssignment.Infrastructure.Services.TenderReadService;

namespace TendersApiAssignment.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDependenciesToApi(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddInfrastructureDatabase(configuration)
            .AddInfrastructureTendersGuruApi(configuration)
            .AddInfrastructureReadService()
            .AddInfrastructureHealthChecks();

        return services;
    }

    public static IServiceCollection AddInfrastructureDependenciesToWorker(this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddInfrastructureDatabase(configuration)
            .AddInfrastructureTendersGuruApi(configuration)
            .AddInfrastructureImportService(configuration);

        return services;
    }
    
    private static IServiceCollection AddInfrastructureDatabase(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var postgresConnectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:Postgres");

        services.AddDbContext<TendersDbContext>(options => 
            options.UseNpgsql(postgresConnectionString));

        return services;
    }
    
    private static IServiceCollection AddInfrastructureTendersGuruApi(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.Configure<TendersGuruSettings>(
            configuration.GetRequiredSection(TendersGuruSettings.SectionName));

        services.AddHttpClient<ITendersGuruApi, TendersGuruApi>((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<TendersGuruSettings>>().Value;
                client.BaseAddress = new Uri(settings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
                client.DefaultRequestHeaders.Add("User-Agent", "TendersApi-Client/1.0");
            })
            .AddTransientHttpErrorPolicy(p => 
                p.WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(2)));

        return services;
    }

    private static IServiceCollection AddInfrastructureImportService(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.Configure<TenderImportSettings>(
            configuration.GetSection(TenderImportSettings.SectionName));

        services.AddScoped<ITenderImportService, TenderImportService>();

        return services;
    }
    
    private static IServiceCollection AddInfrastructureReadService(this IServiceCollection services)
    {
        services.AddScoped<ITenderReadService, TenderReadService>();
        return services;
    }
    
    private static IServiceCollection AddInfrastructureHealthChecks(
        this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<TendersGuruApiHealthCheck>("TendersGuru External API", tags: ["external"]);
            
        return services;
    }
}
using ChaosCompass.Application.Ports;
using ChaosCompass.Infrastructure.Persistence;
using ChaosCompass.Infrastructure.PoeNinja;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ChaosCompass.Infrastructure;

/// <summary>
/// Registriert alle Infrastruktur-Implementierungen im DI-Container (Dependency Inversion, ADR-01).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registriert Datenbank, Repositories und poe.ninja-Client.
    /// </summary>
    /// <param name="services">Service-Collection.</param>
    /// <param name="configuration">Anwendungskonfiguration.</param>
    /// <returns>Die Service-Collection für Verkettung.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=chaoscompass.db";
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connectionString));

        services.AddScoped<IStrategyRepository, EfStrategyRepository>();
        services.AddScoped<IItemGroupRepository, EfItemGroupRepository>();
        services.AddScoped<IManualPriceRepository, EfManualPriceRepository>();
        services.AddScoped<IMarketSnapshotRepository, EfMarketSnapshotRepository>();

        services.Configure<PoeNinjaOptions>(configuration.GetSection("PoeNinja"));
        services.AddHttpClient<IMarketDataSource, PoeNinjaClient>((sp, http) =>
        {
            var options = sp.GetRequiredService<IOptions<PoeNinjaOptions>>().Value;
            http.BaseAddress = options.BaseUrl;
            http.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            http.DefaultRequestHeaders.UserAgent.ParseAdd("ChaosCompass/1.0 (local desktop tool)");
        });

        return services;
    }
}

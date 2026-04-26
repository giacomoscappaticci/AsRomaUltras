using AsRomaUltras.Application.Abstractions;
using AsRomaUltras.Infrastructure.Configuration;
using AsRomaUltras.Infrastructure.Persistence;
using AsRomaUltras.Infrastructure.Seed;
using AsRomaUltras.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AsRomaUltras.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            var provider = GetDatabaseProvider(configuration);

            if (provider.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase))
            {
                var connectionString = configuration.GetConnectionString("PostgreSql")
                    ?? throw new InvalidOperationException("Missing PostgreSql connection string.");
                options.UseNpgsql(connectionString);
            }
            else
            {
                var connectionString = configuration.GetConnectionString("Sqlite")
                    ?? throw new InvalidOperationException("Missing Sqlite connection string.");
                options.UseSqlite(connectionString);
            }
        });

        services.AddScoped<ISiteContentService, SiteContentService>();
        return services;
    }

    public static async Task InitialiseDatabaseAsync(this IServiceProvider serviceProvider, IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var provider = GetDatabaseProvider(configuration);
        var applyMigrationsOnStartup = GetFlag(configuration, "ApplyMigrationsOnStartup", true);
        var seedDevelopmentData = GetFlag(configuration, "SeedDevelopmentData", true);

        if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            EnsureSqliteDirectoryExists(configuration);
        }

        if (!applyMigrationsOnStartup)
        {
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase) && seedDevelopmentData)
        {
            await DevelopmentDataSeeder.SeedAsync(dbContext, cancellationToken);
        }
    }

    private static void EnsureSqliteDirectoryExists(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Sqlite");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return;
        }

        const string dataSourcePrefix = "Data Source=";
        if (!connectionString.StartsWith(dataSourcePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var filePath = connectionString[dataSourcePrefix.Length..].Trim();
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static string GetDatabaseProvider(IConfiguration configuration) =>
        configuration[$"{DatabaseSettings.SectionName}:Provider"]
        ?? configuration["DatabaseProvider"]
        ?? "Sqlite";

    private static bool GetFlag(IConfiguration configuration, string key, bool defaultValue)
    {
        var rawValue = configuration[$"{DatabaseSettings.SectionName}:{key}"];
        return bool.TryParse(rawValue, out var parsedValue) ? parsedValue : defaultValue;
    }
}

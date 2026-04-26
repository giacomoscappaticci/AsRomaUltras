using AsRomaUltras.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AsRomaUltras.Infrastructure.Persistence;

public sealed class DesignTimeAppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var apiDirectory = File.Exists(Path.Combine(currentDirectory, "appsettings.json"))
            ? currentDirectory
            : Path.GetFullPath(Path.Combine(currentDirectory, "..", "AsRomaUltras.Api"));

        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var provider = configuration[$"{DatabaseSettings.SectionName}:Provider"]
            ?? configuration["DatabaseProvider"]
            ?? "Sqlite";
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        if (provider.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = configuration.GetConnectionString("PostgreSql")
                ?? throw new InvalidOperationException("Missing PostgreSql connection string.");
            optionsBuilder.UseNpgsql(connectionString);
        }
        else
        {
            var connectionString = configuration.GetConnectionString("Sqlite")
                ?? throw new InvalidOperationException("Missing Sqlite connection string.");
            optionsBuilder.UseSqlite(connectionString);
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}

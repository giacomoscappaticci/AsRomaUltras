namespace AsRomaUltras.Infrastructure.Configuration;

public sealed class DatabaseSettings
{
    public const string SectionName = "Database";

    public string Provider { get; set; } = "Sqlite";
    public bool ApplyMigrationsOnStartup { get; set; } = true;
    public bool SeedDevelopmentData { get; set; } = true;
}

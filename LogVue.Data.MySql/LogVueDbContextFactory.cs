using Microsoft.Extensions.Logging.Abstractions;

namespace LogVue.Data.MySql;

/// <summary>Creates MySQL contexts. The migration history table is unqualified. Entity Framework logging is off, so an insert is not stored again.</summary>
public class LogVueDbContextFactory(string connectionString, string? serverVersion = null) : ILogVueDbContextFactory
{
    private DbContextOptions<LogVueDbContext> Options => field ??= BuildOptions(connectionString, serverVersion);

    /// <summary>The provider name, <see cref="Constants.DatabaseProviders.MySql"/>.</summary>
    public string ProviderName => Constants.DatabaseProviders.MySql;

    /// <summary>A context for the connection string this factory was created with.</summary>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext() => new LogVueDbContext(Options);

    /// <summary>A context for another connection string. This factory's own string is left unchanged.</summary>
    /// <param name="connectionString">The MySQL connection string.</param>
    /// <returns>A new context. The caller disposes it.</returns>
    public DbContext GetContext(string connectionString) => new LogVueDbContext(BuildOptions(connectionString, serverVersion));

    internal static DbContextOptions<LogVueDbContext> BuildOptions(string connectionString, string? serverVersion = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LogVueDbContext>();

        optionsBuilder.UseMySql(connectionString, MySqlServerVersions.Resolve(serverVersion), mySql => mySql
            .MigrationsAssembly(typeof(LogVueDbContext).Assembly.GetName().Name)
            .MigrationsHistoryTable(Constants.MigrationsHistoryTable));

        // LogVue writes through this context. If EF logged its own INSERTs, they would be stored again.
        optionsBuilder.UseLoggerFactory(NullLoggerFactory.Instance);

        return optionsBuilder.Options;
    }
}
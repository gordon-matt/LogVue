using Microsoft.EntityFrameworkCore.Design;

namespace LogVue.Data.Sqlite;

/// <summary>
/// Used by <c>dotnet ef</c> so migrations can be generated without a host application.
/// </summary>
public class LogVueDbContextDesignTimeFactory : IDesignTimeDbContextFactory<LogVueDbContext>
{
    /// <summary>A context aimed at <c>Data Source=logvue_design.db</c>. The arguments are ignored, and nothing is opened.</summary>
    /// <param name="args">Ignored. The factory does not read host configuration.</param>
    /// <returns>The design-time context.</returns>
    public LogVueDbContext CreateDbContext(string[] args) =>
        new(LogVueDbContextFactory.BuildOptions("Data Source=logvue_design.db"));
}
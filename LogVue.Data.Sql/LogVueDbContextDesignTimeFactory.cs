using Microsoft.EntityFrameworkCore.Design;

namespace LogVue.Data.Sql;

/// <summary>
/// Used by <c>dotnet ef</c> so migrations can be generated without a running SQL Server.
/// </summary>
public class LogVueDbContextDesignTimeFactory : IDesignTimeDbContextFactory<LogVueDbContext>
{
    /// <summary>
    /// A context aimed at <c>Server=localhost;Database=logvue_design;Trusted_Connection=True;TrustServerCertificate=True</c>.
    /// The arguments are ignored, and nothing is opened.
    /// </summary>
    /// <param name="args">Ignored. The factory does not read host configuration.</param>
    /// <returns>The design-time context.</returns>
    public LogVueDbContext CreateDbContext(string[] args) =>
        new(LogVueDbContextFactory.BuildOptions(
            "Server=localhost;Database=logvue_design;Trusted_Connection=True;TrustServerCertificate=True"));
}
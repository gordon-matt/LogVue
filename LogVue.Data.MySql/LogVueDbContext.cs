namespace LogVue.Data.MySql;

/// <summary>The MySQL context. Tables are prefixed with <c>LogVue_</c> because a MySQL schema is a database.</summary>
public class LogVueDbContext(DbContextOptions<LogVueDbContext> options) : LogVueDbContextBase(options)
{
    /// <inheritdoc/>
    protected override bool SupportsSchemas => false;
}

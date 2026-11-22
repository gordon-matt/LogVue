namespace LogVue.Data.Sql;

/// <summary>The SQL Server context. Tables live in the <c>logvue</c> schema.</summary>
public class LogVueDbContext(DbContextOptions<LogVueDbContext> options) : LogVueDbContextBase(options)
{
}
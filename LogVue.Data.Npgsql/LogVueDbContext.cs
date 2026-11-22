namespace LogVue.Data.Npgsql;

/// <summary>The PostgreSQL context. Tables live in the <c>logvue</c> schema.</summary>
public class LogVueDbContext(DbContextOptions<LogVueDbContext> options) : LogVueDbContextBase(options)
{
}
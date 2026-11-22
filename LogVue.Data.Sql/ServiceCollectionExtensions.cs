using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue.Data.Sql;

/// <summary>Registers SQL Server as the store for LogVue.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores LogVue's logs in SQL Server. Tables and the migration history live in the <c>logvue</c> schema.</summary>
        /// <param name="connectionString">The SQL Server connection string.</param>
        /// <returns>The same service collection. A factory or query dialect already registered is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or white space.</exception>
        public IServiceCollection AddLogVueSqlServer(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<ILogVueDbContextFactory>();
            services.AddSingleton<ILogVueDbContextFactory>(new LogVueDbContextFactory(connectionString));

            services.RemoveAll<ILogVueQueryDialect>();
            services.AddSingleton<ILogVueQueryDialect, DefaultQueryDialect>();

            return services;
        }
    }
}
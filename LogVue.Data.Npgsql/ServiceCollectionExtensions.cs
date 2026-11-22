using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue.Data.Npgsql;

/// <summary>Registers PostgreSQL as the store for LogVue.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores LogVue's logs in PostgreSQL. Tables and the migration history live in the <c>logvue</c> schema. Comparisons ignore case.</summary>
        /// <param name="connectionString">The PostgreSQL connection string.</param>
        /// <returns>The same service collection. A factory or query dialect already registered is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or white space.</exception>
        public IServiceCollection AddLogVueNpgsql(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<ILogVueDbContextFactory>();
            services.AddSingleton<ILogVueDbContextFactory>(new LogVueDbContextFactory(connectionString));

            services.RemoveAll<ILogVueQueryDialect>();
            services.AddSingleton<ILogVueQueryDialect, NpgsqlQueryDialect>();

            return services;
        }
    }
}
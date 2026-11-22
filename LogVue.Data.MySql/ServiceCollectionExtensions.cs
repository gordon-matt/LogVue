using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue.Data.MySql;

/// <summary>Registers MySQL as the store for LogVue.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Stores LogVue's logs in MySQL. Tables are prefixed with <c>LogVue_</c>. The escape character for a pattern is <c>!</c>.</summary>
        /// <param name="connectionString">The MySQL connection string.</param>
        /// <returns>The same service collection. A factory or query dialect already registered is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or white space.</exception>
        public IServiceCollection AddLogVueMySql(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.RemoveAll<ILogVueDbContextFactory>();
            services.AddSingleton<ILogVueDbContextFactory>(new LogVueDbContextFactory(connectionString));

            services.RemoveAll<ILogVueQueryDialect>();
            services.AddSingleton<ILogVueQueryDialect, MySqlQueryDialect>();

            return services;
        }
    }
}
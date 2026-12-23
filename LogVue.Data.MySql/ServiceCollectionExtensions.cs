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
        /// <param name="serverVersion">
        /// Optional MySQL or MariaDB version. Blank uses <c>Database__ServerVersion</c>, then the latest supported MySQL version.
        /// Use <c>mariadb</c> or a value such as <c>10.11.6-mariadb</c> for MariaDB.
        /// </param>
        /// <returns>The same service collection. A factory or query dialect already registered is replaced.</returns>
        /// <exception cref="ArgumentException"><paramref name="connectionString"/> is <see langword="null"/> or white space.</exception>
        public IServiceCollection AddLogVueMySql(string connectionString, string? serverVersion = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
            MySqlServerVersions.ApplyConfigured(serverVersion);

            services.RemoveAll<ILogVueDbContextFactory>();
            services.AddSingleton<ILogVueDbContextFactory>(new LogVueDbContextFactory(connectionString, serverVersion));

            services.RemoveAll<ILogVueQueryDialect>();
            services.AddSingleton<ILogVueQueryDialect, MySqlQueryDialect>();

            return services;
        }
    }
}
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue.Data.Sqlite;

/// <summary>Registers SQLite as the store for LogVue.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Stores LogVue's logs in SQLite.
        /// </summary>
        /// <param name="connectionString">
        /// A SQLite connection string. When omitted or blank, logs go to <c>LogVue.db</c> under
        /// <c>LocalApplicationData</c>, in a folder named after the entry assembly, or <c>LogVue</c> when there is none.
        /// That folder is created when it is missing. The file survives redeployments of the app's own folder.
        /// </param>
        /// <returns>The same service collection. A factory or query dialect already registered is replaced.</returns>
        public IServiceCollection AddLogVueSqlite(string? connectionString = null)
        {
            string resolved = string.IsNullOrWhiteSpace(connectionString)
                ? $"Data Source={DefaultDatabasePath()}"
                : connectionString;

            services.RemoveAll<ILogVueDbContextFactory>();
            services.AddSingleton<ILogVueDbContextFactory>(new LogVueDbContextFactory(resolved));

            services.RemoveAll<ILogVueQueryDialect>();
            services.AddSingleton<ILogVueQueryDialect, DefaultQueryDialect>();

            return services;
        }
    }

    private static string DefaultDatabasePath()
    {
        string appName = Assembly.GetEntryAssembly()?.GetName().Name ?? "LogVue";

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            appName,
            "LogVue.db");
    }
}
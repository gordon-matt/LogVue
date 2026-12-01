using LogVue.Services.Hosting;
using LogVue.Services.LogEntries;
using LogVue.Services.Logging;
using LogVue.Services.SavedQueries;
using LogVue.Services.Settings;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue.Services;

/// <summary>Registers ingestion, the query services, and the Microsoft logger provider.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers LogVue's services, the Microsoft logger provider and background work. A storage
        /// provider must be added as well, from one of the <c>LogVue.Data.*</c> packages.
        /// </summary>
        /// <param name="configure">Adjusts the options. <see langword="null"/> keeps the defaults.</param>
        /// <returns>
        /// The same service collection. A gate, writer, dialect, or service the host already registered is left in place.
        /// The logger provider is added alongside any the host already has.
        /// </returns>
        /// <remarks>
        /// A blank <see cref="LogVueOptions.BasePath"/> becomes <c>/logvue</c>. Any other path is trimmed and given one leading slash.
        /// The host can start with no database. Entries are not stored until a provider is registered and the host starts again.
        /// </remarks>
        public IServiceCollection AddLogVueServices(Action<LogVueOptions>? configure = null)
        {
            services.AddLocalize(isLibrary: true);
            services.AddOptions<LogVueOptions>()
                .Configure(options => configure?.Invoke(options))
                .PostConfigure(options => options.BasePath = NormalizeBasePath(options.BasePath));

            services.TryAddSingleton(TimeProvider.System);
            services.TryAddSingleton<ILogVueQueryDialect, DefaultQueryDialect>();

            services.TryAddSingleton<LogVueDatabaseState>();
            services.TryAddSingleton<LogLevelGate>();
            services.TryAddSingleton<ILogLevelGate>(provider => provider.GetRequiredService<LogLevelGate>());
            services.TryAddSingleton<LogEventQueue>();
            services.TryAddSingleton<ILogEventWriter>(provider => provider.GetRequiredService<LogEventQueue>());
            services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, LogVueLoggerProvider>());

            // Closed registrations against LogVue's own factory. A host built on Extenso maps the
            // open IRepository<> to its own IDbContextFactory, and closed registrations win, so
            // the two never cross.
            services.TryAddScoped(LogVueRepository<LogEntry>);
            services.TryAddScoped(LogVueRepository<LogEntryProperty>);
            services.TryAddScoped(LogVueRepository<SavedQuery>);

            services.TryAddScoped<ILogEntryService, LogEntryService>();
            services.TryAddScoped<ISavedQueryService, SavedQueryService>();
            // Scoped so the rejection message uses the caller's localizer. The level itself stays on the singleton gate.
            services.TryAddScoped<IMinimumLevelService, MinimumLevelService>();

            services.AddHostedService<LogVueDatabaseInitializer>();
            services.AddHostedService<LogVueRetentionService>();
            services.AddHostedService<LogIngestionService>();

            return services;
        }
    }

    private static IRepository<TEntity> LogVueRepository<TEntity>(IServiceProvider provider)
        where TEntity : class, IEntity =>
        new EntityFrameworkRepository<TEntity>(provider.GetRequiredService<ILogVueDbContextFactory>());

    private static string NormalizeBasePath(string? basePath)
    {
        string trimmed = (basePath ?? string.Empty).Trim().Trim('/');
        return trimmed.Length == 0 ? "/logvue" : "/" + trimmed;
    }
}
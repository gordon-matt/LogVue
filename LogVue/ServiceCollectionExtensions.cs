using Heroicsoft.NetForge.Abstractions.Auth;
using Heroicsoft.NetForge.Components;
using Localize.Components;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LogVue;

/// <summary>Registers the dashboard, its services, and the Microsoft logger provider.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the LogVue dashboard, its services and the <c>ILogger</c> provider. Pair with a
        /// storage provider (<c>AddLogVueSqlite</c>, <c>AddLogVueSqlServer</c>, <c>AddLogVueNpgsql</c>
        /// or <c>AddLogVueMySql</c>) and <c>app.MapLogVue()</c>. Hosts that log only through Serilog's
        /// pipeline also call <c>WriteTo.LogVue</c> from the <c>LogVue.Providers.Serilog</c> package.
        /// </summary>
        /// <param name="configure">Adjusts the options. <see langword="null"/> keeps the defaults.</param>
        /// <returns>The same service collection. An authentication mode the host already chose is left in place.</returns>
        public IServiceCollection AddLogVue(Action<LogVueOptions>? configure = null)
        {
            services.AddLogVueServices(configure);

            // Safe alongside a host that is itself a Blazor app: both calls are idempotent.
            services.AddRazorComponents().AddInteractiveServerComponents();
            // Before AddNetForgeComponents, which otherwise supplies "no sign-in". A host that already
            // chose a mode keeps it. The shell reads ForgeUiOptions for the shared theme key, and a host
            // that also calls AddNetForgeComponents keeps its own key.
            services.TryAddSingleton<IAuthProviderService>(new AuthProviderService(AuthProvider.Identity, null));
            services.AddNetForgeComponents();
            services.AddNetForgeMenuContributor<LogVueMenuContributor>();
            services.AddLocalizeLanguageSwitch();

            return services;
        }
    }
}
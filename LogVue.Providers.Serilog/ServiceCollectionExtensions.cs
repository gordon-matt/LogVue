using LogVue.Providers;
using LogVue.Providers.Serilog;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog.Core;

namespace LogVue;

/// <summary>Points the dashboard's level picker at a Serilog level switch.</summary>
public static class SerilogServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Points the dashboard's level picker at a Serilog <see cref="LoggingLevelSwitch"/>.
        /// Pass the same instance to <c>MinimumLevel.ControlledBy</c> and <c>WriteTo.LogVue</c>
        /// when the picker should govern every Serilog sink, not only what LogVue stores.
        /// Call this as well as <c>AddLogVue</c>; either order works.
        /// </summary>
        /// <param name="levelSwitch">The switch the picker reads and writes. It replaces any level gate already registered.</param>
        /// <returns>The same service collection.</returns>
        public IServiceCollection AddLogVueSerilog(LoggingLevelSwitch levelSwitch)
        {
            services.Replace(ServiceDescriptor.Singleton<ILogLevelGate>(new SerilogLogLevelGate(levelSwitch)));
            return services;
        }
    }
}
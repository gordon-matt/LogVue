using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.WebAssets;
using Localize.Components;
using LogVue.Components;
using Microsoft.AspNetCore.Routing;

namespace LogVue;

/// <summary>Mounts the dashboard and its Blazor circuit.</summary>
public static class EndpointRouteBuilderExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>
        /// Mounts the dashboard at <see cref="LogVueOptions.BasePath"/>. The returned group covers
        /// every LogVue endpoint, including the Blazor circuit, so it is the place to require
        /// authorization:
        /// <code>app.MapLogVue().RequireAuthorization("Administrators");</code>
        /// </summary>
        /// <returns>The route group for every LogVue endpoint, including the Blazor circuit.</returns>
        /// <remarks>
        /// The circuit script is served from the host's web root. When that file is missing the request answers 404
        /// and explains that the host needs the ASP.NET Core web assets. The dashboard posts no form, so antiforgery is not required.
        /// The culture switch is mapped on the host, and the request culture is read from its cookie. A host that already did both is left as it was.
        /// </remarks>
        public RouteGroupBuilder MapLogVue()
        {
            if (endpoints is IApplicationBuilder app)
            {
                app.UseLocalize();
            }

            endpoints.MapLocalizeCulture();

            var options = endpoints.ServiceProvider.GetRequiredService<IOptions<LogVueOptions>>().Value;

            endpoints.MapEmbeddedContent(typeof(EndpointRouteBuilderExtensions).Assembly);
            endpoints.MapNetForgeAssets();

            var group = endpoints.MapGroup(options.BasePath);

            // The circuit script and Blazor's JS initializers are requested relative to the
            // dashboard's <base href>. Serving them from the mount path keeps the hub connection
            // under that path too, away from any Blazor app the host runs itself.
            group.MapBlazorFrameworkFiles();

            // Antiforgery is disabled because the dashboard is entirely interactive: it never posts
            // a form, and requiring the middleware would make UseAntiforgery a host prerequisite.
            group.MapRazorComponents<LogVueApp>()
                .AddInteractiveServerRenderMode()
                .DisableAntiforgery();

            return group;
        }
    }
}
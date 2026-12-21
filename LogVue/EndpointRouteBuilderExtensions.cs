using Heroicsoft.NetForge.Components;
using Heroicsoft.NetForge.WebAssets;
using Localize.Components;
using LogVue.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using System.Diagnostics.CodeAnalysis;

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
            group.MapGet("_framework/{*path}", ServeFrameworkFile).ExcludeFromDescription();

            // Antiforgery is disabled because the dashboard is entirely interactive: it never posts
            // a form, and requiring the middleware would make UseAntiforgery a host prerequisite.
            group.MapRazorComponents<LogVueApp>()
                .AddInteractiveServerRenderMode()
                .DisableAntiforgery();

            return group;
        }
    }

    /// <summary>
    /// Serves a framework file from the host web root under the dashboard mount path. Blazor
    /// resolves <c>blazor.web.js</c> and JS initializers such as the Development hot-reload module
    /// against <c>&lt;base href&gt;</c>, so those requests never reach the host's own
    /// <c>/_framework</c> endpoint. Reading through the web root file provider finds the files both
    /// in development (from the static web assets manifest) and after publishing (in wwwroot).
    /// </summary>
    private static IResult ServeFrameworkFile(string? path, IWebHostEnvironment environment)
    {
        if (!IsSafeFrameworkPath(path))
        {
            return Results.NotFound();
        }

        IFileInfo file = environment.WebRootFileProvider.GetFileInfo("_framework/" + path);

        if (!file.Exists)
        {
            return string.Equals(path, "blazor.web.js", StringComparison.OrdinalIgnoreCase)
                ? Results.Problem(
                    "blazor.web.js was not found in the web root. LogVue needs the host to be built with " +
                    "the ASP.NET Core Web SDK, and static web assets to be enabled outside Development " +
                    "(they are copied into wwwroot on publish).",
                    statusCode: StatusCodes.Status404NotFound)
                : Results.NotFound();
        }

        string contentType = frameworkContentTypes.TryGetContentType(path, out string? mappedType)
            ? mappedType
            : "application/octet-stream";

        return file.PhysicalPath is { } physicalPath
            ? Results.File(physicalPath, contentType)
            : Results.Stream(file.CreateReadStream(), contentType, lastModified: file.LastModified);
    }

    /// <summary>Rejects paths that would leave the host <c>_framework</c> folder.</summary>
    private static bool IsSafeFrameworkPath([NotNullWhen(true)] string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        return !path.Contains("..", StringComparison.Ordinal)
            && !Path.IsPathRooted(path)
            && path.IndexOfAny(['\\', ':']) < 0;
    }

    private static readonly FileExtensionContentTypeProvider frameworkContentTypes = new();
}
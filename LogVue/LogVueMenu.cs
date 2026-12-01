using Heroicsoft.NetForge.Components.Navigation;
using Localize;

namespace LogVue;

/// <summary>Puts the dashboard on the host menu. The host places it with <c>AddLogVue()</c>.</summary>
public sealed class LogVueMenuContributor(IOptions<LogVueOptions> options) : INetForgeMenuContributor
{
    // A singleton. A scoped IStringLocalizer captured here would stay on the first request.
    // This localizer reads the culture when Contribute runs.
    private readonly IStringLocalizer T = new LanguagePackLocalizer([]);

    /// <summary>The contributor name passed to <c>AddContributor</c>. The value is <c>LogVue</c>.</summary>
    public string Name => "LogVue";

    /// <summary>The menu used when the host does not place this contributor. The value is <c>Maintenance</c>.</summary>
    public string DefaultMenu => "Maintenance";

    /// <summary>Adds a LogVue item whose address is <see cref="LogVueOptions.BasePath"/>.</summary>
    /// <param name="group">The menu group that receives the item.</param>
    /// <param name="configure">Adjusts the item after it is built. <see langword="null"/> keeps the title LogVue and the logs icon.</param>
    public void Contribute(INetForgeMenuGroupBuilder group, Action<NetForgeMenuItemOptions>? configure) => group.AddCustom(item =>
    {
        item.Title = T[LogVueStrings.Nav.Title];
        item.Icon = "logs";
        item.Url = options.Value.BasePath;
        configure?.Invoke(item);
    });
}

/// <summary>Places the LogVue contributor on a menu group.</summary>
public static class LogVueMenuExtensions
{
    extension(INetForgeMenuGroupBuilder menu)
    {
        /// <summary>Adds the LogVue contributor to this group. The callback can retitle the item.</summary>
        /// <param name="configure">Adjusts the menu item. <see langword="null"/> keeps the title LogVue and the logs icon.</param>
        /// <returns>The same menu group.</returns>
        public INetForgeMenuGroupBuilder AddLogVue(Action<NetForgeMenuItemOptions>? configure = null) =>
            menu.AddContributor("LogVue", configure);
    }
}
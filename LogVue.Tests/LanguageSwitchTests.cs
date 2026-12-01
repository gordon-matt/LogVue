using Heroicsoft.NetForge.Components.Layout;
using Localize.Components;
using LogVue;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LogVue.Tests;

public class LanguageSwitchTests
{
    [Fact]
    public async Task The_dashboard_registers_one_language_menu_from_the_shipped_packs()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLogVue();
        await using var provider = services.BuildServiceProvider();

        var menus = provider.GetServices<ShellToolbarItem>()
            .Where(item => item.ComponentType == typeof(LanguageMenu))
            .ToList();
        Assert.Single(menus);

        await using var scope = provider.CreateAsyncScope();
        var choices = await LanguageChoices.ListAsync(scope.ServiceProvider);
        Assert.Contains(choices, choice => choice.Code == "fr-FR");
    }
}

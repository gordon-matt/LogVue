using System.Reflection;
using Localize;
using LogVue.Services.Localization;

namespace LogVue.Tests;

public class LocalizationTests
{
    [Fact]
    public void Invariant_pack_has_english_for_every_key()
    {
        var pack = new LanguagePackInvariant().LocalizedStrings;
        var keys = typeof(LogVueStrings)
            .GetNestedTypes()
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string) && field.Name != "Prefix")
            .Select(field => (string)field.GetRawConstantValue()!);

        foreach (string key in keys)
        {
            Assert.True(pack.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), key);
        }
    }

    [Fact]
    public void Culture_packs_translate_every_invariant_key()
    {
        var invariant = new LanguagePackInvariant().LocalizedStrings;
        string[] cultures =
        [
            "ar", "de-AT", "de-DE", "en", "es-ES", "es-MX", "fr-CA", "fr-FR", "he", "hi", "id", "it",
            "ja", "ko", "nl", "pl", "pt-BR", "pt-PT", "ru", "sv", "tr", "vi", "zh-Hans", "zh-Hant",
        ];

        var packs = typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type != typeof(LanguagePackInvariant) && type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .ToArray();

        Assert.Equal(cultures.OrderBy(culture => culture, StringComparer.Ordinal), packs.Select(pack => pack.CultureCode).OrderBy(culture => culture, StringComparer.Ordinal));

        foreach (var pack in packs)
        {
            Assert.Equal(invariant.Count, pack.LocalizedStrings.Count);
            foreach (var (key, english) in invariant)
            {
                Assert.True(pack.LocalizedStrings.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value), $"{pack.CultureCode} {key}");
                Assert.Equal(english.Contains("{0}", StringComparison.Ordinal), value!.Contains("{0}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{1}", StringComparison.Ordinal), value.Contains("{1}", StringComparison.Ordinal));
                Assert.Equal(english.Contains("{2}", StringComparison.Ordinal), value.Contains("{2}", StringComparison.Ordinal));
            }
        }

        Assert.NotEqual(invariant[LogVueStrings.Common.Save], Pack("fr-FR")[LogVueStrings.Common.Save]);
        Assert.NotEqual(Pack("fr-FR")[LogVueStrings.Common.Save], Pack("fr-CA")[LogVueStrings.Common.Save]);
        Assert.NotEqual(Pack("de-DE")[LogVueStrings.Common.Save], Pack("de-AT")[LogVueStrings.Common.Save]);
        Assert.NotEqual(Pack("es-ES")[LogVueStrings.Logs.CouldNotRead], Pack("es-MX")[LogVueStrings.Logs.CouldNotRead]);
        Assert.NotEqual(Pack("pt-BR")[LogVueStrings.Logs.CouldNotRead], Pack("pt-PT")[LogVueStrings.Logs.CouldNotRead]);
        Assert.NotEqual(Pack("zh-Hans")[LogVueStrings.Nav.Logs], Pack("zh-Hant")[LogVueStrings.Nav.Logs]);
    }

    private static IDictionary<string, string> Pack(string culture) =>
        typeof(LanguagePackInvariant).Assembly
            .GetTypes()
            .Where(type => type.GetCustomAttribute<LocalizePackAttribute>() is not null)
            .Select(type => (ILanguagePack)Activator.CreateInstance(type)!)
            .Single(pack => pack.CultureCode == culture)
            .LocalizedStrings;
}
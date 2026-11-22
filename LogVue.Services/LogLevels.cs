namespace LogVue.Services;

/// <summary>Names and short forms for <see cref="LogVueLevel"/>.</summary>
public static class LogLevels
{
    /// <summary>Most severe first, which is the order the dashboard lists them in.</summary>
    public static IReadOnlyList<LogVueLevel> All { get; } =
    [
        LogVueLevel.Fatal,
        LogVueLevel.Error,
        LogVueLevel.Warning,
        LogVueLevel.Information,
        LogVueLevel.Debug,
        LogVueLevel.Verbose,
    ];

    /// <summary>
    /// Accepts Serilog's names, their Microsoft.Extensions.Logging equivalents, the short forms, and the digits 0 through 5.
    /// The match ignores case and surrounding whitespace.
    /// </summary>
    /// <param name="value">The text to read. <see langword="null"/> or an unknown word does not parse.</param>
    /// <param name="level">The level, or the default value when this method returns <see langword="false"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="value"/> is a known level.</returns>
    public static bool TryParse(string? value, out LogVueLevel level)
    {
        level = default;

        LogVueLevel? parsed = value?.Trim().ToLowerInvariant() switch
        {
            "verbose" or "trace" or "vrb" or "0" => LogVueLevel.Verbose,
            "debug" or "dbg" or "1" => LogVueLevel.Debug,
            "information" or "info" or "inf" or "2" => LogVueLevel.Information,
            "warning" or "warn" or "wrn" or "3" => LogVueLevel.Warning,
            "error" or "err" or "4" => LogVueLevel.Error,
            "fatal" or "critical" or "ftl" or "5" => LogVueLevel.Fatal,
            _ => null,
        };

        if (parsed is null)
        {
            return false;
        }

        level = parsed.Value;
        return true;
    }

    /// <summary>The three-letter name shown in the dashboard: VRB, DBG, INF, WRN, ERR, or FTL.</summary>
    /// <param name="level">The level.</param>
    /// <returns>The short name. An undefined value returns the enum name in upper case.</returns>
    public static string ShortName(LogVueLevel level) => level switch
    {
        LogVueLevel.Verbose => "VRB",
        LogVueLevel.Debug => "DBG",
        LogVueLevel.Information => "INF",
        LogVueLevel.Warning => "WRN",
        LogVueLevel.Error => "ERR",
        LogVueLevel.Fatal => "FTL",
        _ => level.ToString().ToUpperInvariant(),
    };
}
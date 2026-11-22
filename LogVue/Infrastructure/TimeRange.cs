namespace LogVue.Infrastructure;

/// <summary>A choice in the time range picker. Relative ranges slide with the clock, so live tail keeps up.</summary>
/// <param name="Key">The value written as <c>range</c> in the address.</param>
/// <param name="Label">The text shown in the picker.</param>
/// <param name="Span">How far back a preset reaches, or <see langword="null"/> for all time and for a custom range.</param>
public sealed record TimeRange(string Key, string Label, TimeSpan? Span)
{
    /// <summary>The address value for all time. The value is <c>all</c>.</summary>
    public const string AllKey = "all";

    /// <summary>The address value for a custom range. The value is <c>custom</c>.</summary>
    public const string CustomKey = "custom";

    /// <summary>All time. It has no span, so the query has no time bound.</summary>
    public static TimeRange All { get; } = new(AllKey, "All time", null);

    /// <summary>A custom range. The from and to values live on the filter, and this choice has no span of its own.</summary>
    public static TimeRange Custom { get; } = new(CustomKey, "Custom range", null);

    /// <summary>The picker choices, from the last 15 minutes through the last 30 days, then all time. Custom is not included.</summary>
    public static IReadOnlyList<TimeRange> Presets { get; } =
    [
        new("15m", "Last 15 minutes", TimeSpan.FromMinutes(15)),
        new("1h", "Last hour", TimeSpan.FromHours(1)),
        new("6h", "Last 6 hours", TimeSpan.FromHours(6)),
        new("24h", "Last 24 hours", TimeSpan.FromHours(24)),
        new("7d", "Last 7 days", TimeSpan.FromDays(7)),
        new("30d", "Last 30 days", TimeSpan.FromDays(30)),
        All,
    ];

    /// <summary>The preset for a key. <c>custom</c> returns <see cref="Custom"/>. Anything else unknown returns <see cref="All"/>.</summary>
    /// <param name="key">The address value. The match ignores case. <see langword="null"/> is all time.</param>
    /// <returns>The matching range.</returns>
    public static TimeRange Find(string? key) =>
        key == CustomKey
            ? Custom
            : Presets.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase)) ?? All;
}
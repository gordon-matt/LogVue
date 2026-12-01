namespace LogVue.Infrastructure;

/// <summary>Localized labels for <see cref="TimeRange"/> choices. The address still stores the range key.</summary>
public static class RangeText
{
    /// <summary>The label for <paramref name="range"/> in the current culture.</summary>
    public static string Label(IStringLocalizer localizer, TimeRange range) => range.Key switch
    {
        "15m" => localizer[LogVueStrings.Range.Last15Minutes],
        "1h" => localizer[LogVueStrings.Range.LastHour],
        "6h" => localizer[LogVueStrings.Range.Last6Hours],
        "24h" => localizer[LogVueStrings.Range.Last24Hours],
        "7d" => localizer[LogVueStrings.Range.Last7Days],
        "30d" => localizer[LogVueStrings.Range.Last30Days],
        TimeRange.CustomKey => localizer[LogVueStrings.Range.Custom],
        _ => localizer[LogVueStrings.Range.All],
    };
}
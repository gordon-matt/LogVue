using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;

namespace LogVue.Infrastructure;

/// <summary>
/// What the dashboard is showing, mirrored in the address bar so a view can be bookmarked,
/// shared, or returned to with the back button.
/// </summary>
public sealed record DashboardFilter
{
    private const string QueryKey = "q";
    private const string LevelsKey = "levels";
    private const string ExceptionsKey = "ex";
    private const string RangeKey = "range";
    private const string FromKey = "from";
    private const string ToKey = "to";

    /// <summary>The search text, or <see langword="null"/> when the address has no <c>q</c> value.</summary>
    public string? Query { get; init; }

    /// <summary>Empty means every level.</summary>
    public IReadOnlySet<LogVueLevel> Levels { get; init; } = new HashSet<LogVueLevel>();

    /// <summary><see langword="true"/> when the address has <c>ex=1</c> or <c>ex=true</c>.</summary>
    public bool ExceptionsOnly { get; init; }

    /// <summary>The time window. A missing or unknown <c>range</c> value is all time.</summary>
    public TimeRange Range { get; init; } = TimeRange.All;

    /// <summary>Only used with <see cref="TimeRange.Custom"/>.</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Only used with <see cref="TimeRange.Custom"/>.</summary>
    public DateTime? ToUtc { get; init; }

    /// <summary><see langword="true"/> when a query, a level, the exception flag, or a range other than all time is set.</summary>
    public bool HasCriteria =>
        !string.IsNullOrWhiteSpace(Query) || Levels.Count > 0 || ExceptionsOnly || Range != TimeRange.All;

    /// <summary>Adds the level when it is absent and removes it when it is present. An empty set means every level.</summary>
    /// <param name="level">The level to add or remove.</param>
    /// <returns>A copy with the level set changed.</returns>
    public DashboardFilter ToggleLevel(LogVueLevel level)
    {
        var levels = new HashSet<LogVueLevel>(Levels);

        if (!levels.Remove(level))
        {
            levels.Add(level);
        }

        return this with { Levels = levels };
    }

    /// <summary>The service-level filter, resolving a relative range against <paramref name="nowUtc"/>.</summary>
    /// <param name="nowUtc">The clock used for a preset such as the last hour. A custom range uses the stored bounds instead.</param>
    /// <returns>The filter the services accept. All time leaves both bounds unset.</returns>
    public LogFilter ToLogFilter(DateTime nowUtc) => new()
    {
        Query = string.IsNullOrWhiteSpace(Query) ? null : Query.Trim(),
        Levels = Levels,
        ExceptionsOnly = ExceptionsOnly,
        FromUtc = Range.Span is TimeSpan span ? nowUtc - span : Range == TimeRange.Custom ? FromUtc : null,
        ToUtc = Range == TimeRange.Custom ? ToUtc : null,
    };

    /// <summary>The current page address with this filter written into the query string.</summary>
    /// <param name="navigation">The navigation manager for the current page.</param>
    /// <param name="includeAllRange">
    /// Writes <c>range=all</c> instead of omitting it. The overview uses that so a bare address
    /// can mean "the default window" while an explicit All still round-trips.
    /// </param>
    /// <returns>The address. Levels are the short names in severity order, and custom bounds use <c>yyyy-MM-ddTHH:mm:ssZ</c>.</returns>
    public string ToUri(NavigationManager navigation, bool includeAllRange = false) => navigation.GetUriWithQueryParameters(
        new Dictionary<string, object?>
        {
            [QueryKey] = string.IsNullOrWhiteSpace(Query) ? null : Query.Trim(),
            [LevelsKey] = Levels.Count == 0
                ? null
                : string.Join(',', LogLevels.All.Where(Levels.Contains).Select(l => LogLevels.ShortName(l).ToLowerInvariant())),
            [ExceptionsKey] = ExceptionsOnly ? "1" : null,
            [RangeKey] = Range == TimeRange.All ? includeAllRange ? TimeRange.AllKey : null : Range.Key,
            [FromKey] = Range == TimeRange.Custom ? FormatDate(FromUtc) : null,
            [ToKey] = Range == TimeRange.Custom ? FormatDate(ToUtc) : null,
        });

    /// <summary>
    /// Reads the filter from an address. An unknown level token is skipped. An unknown range becomes all time.
    /// A custom bound that does not parse is left unset.
    /// </summary>
    /// <param name="uri">The absolute address, including the query string.</param>
    /// <returns>The filter. Dates are read as UTC.</returns>
    public static DashboardFilter FromUri(string uri)
    {
        var query = QueryHelpers.ParseQuery(new Uri(uri).Query);

        string? Get(string key)
        {
            return query.TryGetValue(key, out var values) ? values.ToString() : null;
        }

        var levels = new HashSet<LogVueLevel>();
        foreach (string part in (Get(LevelsKey) ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            if (LogLevels.TryParse(part, out var level))
            {
                levels.Add(level);
            }
        }

        var range = TimeRange.Find(Get(RangeKey));

        return new DashboardFilter
        {
            Query = Get(QueryKey),
            Levels = levels,
            ExceptionsOnly = Get(ExceptionsKey) is "1" or "true",
            Range = range,
            FromUtc = range == TimeRange.Custom ? ParseDate(Get(FromKey)) : null,
            ToUtc = range == TimeRange.Custom ? ParseDate(Get(ToKey)) : null,
        };
    }

    private static string? FormatDate(DateTime? value) =>
        value?.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);

    private static DateTime? ParseDate(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed
            : null;
}
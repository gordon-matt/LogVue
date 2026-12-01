using System.Globalization;

namespace LogVue.Infrastructure;

/// <summary>
/// Presents UTC timestamps in the browser's time zone, or in UTC. The circuit runs on the server,
/// whose own time zone says nothing about the person looking at the logs.
/// </summary>
public sealed class TimeDisplay
{
    /// <summary>A display that leaves timestamps in UTC.</summary>
    public static TimeDisplay Utc { get; } = new(TimeZoneInfo.Utc, isUtc: true);

    private TimeDisplay(TimeZoneInfo zone, bool isUtc)
    {
        Zone = zone;
        IsUtc = isUtc;
    }

    /// <summary>The zone timestamps are shown in.</summary>
    public TimeZoneInfo Zone { get; }

    /// <summary><see langword="true"/> for <see cref="Utc"/>.</summary>
    public bool IsUtc { get; }

    /// <summary><c>UTC</c>, or the zone id when this is a browser zone.</summary>
    public string Label => IsUtc ? "UTC" : Zone.Id;

    /// <summary>Falls back to UTC when the browser reports a zone this server doesn't know.</summary>
    public static TimeDisplay ForBrowser(string? timeZoneId) => !string.IsNullOrWhiteSpace(timeZoneId) && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var zone)
            ? new TimeDisplay(zone, isUtc: false)
            : Utc;

    /// <summary>The same instant in <see cref="Zone"/>. The value is stamped UTC before it is converted.</summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <returns>The local time, with its kind set by the conversion.</returns>
    public DateTime ToDisplay(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone);

    /// <summary>A time the person typed, read as <see cref="Zone"/>, converted to UTC.</summary>
    /// <param name="display">The time as shown. Its kind is treated as unspecified.</param>
    /// <returns>The UTC time.</returns>
    public DateTime ToUtc(DateTime display) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(display, DateTimeKind.Unspecified), Zone);

    /// <summary>The instant as <c>yyyy-MM-dd HH:mm:ss.fff</c> in <see cref="Zone"/>, using the invariant culture.</summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <returns>The formatted time.</returns>
    public string Format(DateTime utc) =>
        ToDisplay(utc).ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);

    /// <summary>The date as <c>yyyy-MM-dd</c> in <see cref="Zone"/>.</summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <returns>The formatted date.</returns>
    public string FormatDate(DateTime utc) =>
        ToDisplay(utc).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>The time of day as <c>HH:mm:ss.fff</c> in <see cref="Zone"/>.</summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <returns>The formatted time of day.</returns>
    public string FormatTime(DateTime utc) =>
        ToDisplay(utc).ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);

    /// <summary>The instant as <c>dddd, d MMMM yyyy HH:mm:ss.fff</c>, followed by <see cref="Label"/> in parentheses.</summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <returns>The long form, using the invariant culture.</returns>
    public string FormatLong(DateTime utc) =>
        $"{ToDisplay(utc).ToString("dddd, d MMMM yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture)} ({Label})";

    /// <summary>
    /// How long ago the instant was. Under a second, or in the future, the text is "just now" in the invariant pack.
    /// </summary>
    /// <param name="utc">The stored timestamp.</param>
    /// <param name="nowUtc">The clock to measure from.</param>
    /// <param name="localizer">The localizer for the relative phrase.</param>
    /// <returns>A short phrase such as <c>5m ago</c>.</returns>
    public static string Relative(DateTime utc, DateTime nowUtc, IStringLocalizer localizer)
    {
        var elapsed = nowUtc - utc;

        return elapsed.TotalSeconds switch
        {
            < 0 => localizer[LogVueStrings.Time.JustNow],
            < 60 => localizer[LogVueStrings.Time.SecondsAgo, (int)elapsed.TotalSeconds],
            < 3600 => localizer[LogVueStrings.Time.MinutesAgo, (int)elapsed.TotalMinutes],
            < 86400 => localizer[LogVueStrings.Time.HoursAgo, (int)elapsed.TotalHours],
            _ => localizer[LogVueStrings.Time.DaysAgo, (int)elapsed.TotalDays],
        };
    }
}
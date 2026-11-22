namespace LogVue.Models;

/// <summary>
/// What to show. Every criterion combines with AND, so narrowing the level never silently
/// discards the query beside it.
/// </summary>
public record LogFilter
{
    /// <summary>Free text, or an expression such as <c>StatusCode = 500 and SourceContext like '%Api%'</c>.</summary>
    public string? Query { get; init; }

    /// <summary>Empty means every level.</summary>
    public IReadOnlyCollection<LogVueLevel> Levels { get; init; } = [];

    /// <summary><see langword="true"/> keeps only entries that stored an exception.</summary>
    public bool ExceptionsOnly { get; init; }

    /// <summary>Inclusive.</summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>Exclusive.</summary>
    public DateTime? ToUtc { get; init; }

    /// <summary><see langword="true"/> when no query, level, exception flag, or time bound is set. That filter matches the whole store.</summary>
    public bool IsEmpty =>
        string.IsNullOrWhiteSpace(Query)
        && Levels.Count == 0
        && !ExceptionsOnly
        && FromUtc is null
        && ToUtc is null;
}

/// <summary>
/// A page of entries, addressed by cursor rather than page number. New entries arriving at the
/// top never shift what "the next page" means, which offset paging gets wrong on a live log.
/// </summary>
public record LogEntrySearchRequest
{
    /// <summary>The query, levels, exception flag, and time range. An empty filter matches everything.</summary>
    public LogFilter Filter { get; init; } = new();

    /// <summary>Only entries older than this id: the next page down.</summary>
    public long? BeforeId { get; init; }

    /// <summary>Only entries newer than this id: what arrived since the last look.</summary>
    public long? AfterId { get; init; }

    /// <summary>How many entries to return. The service clamps this to between 1 and 1000. The default is 100.</summary>
    public int PageSize { get; init; } = 100;
}

/// <summary>One page of entries, plus whether another page remains.</summary>
/// <param name="Items">The page, newest first.</param>
/// <param name="HasMore">
/// For a <see cref="LogEntrySearchRequest.BeforeId"/> page, whether older entries remain. For an
/// <see cref="LogEntrySearchRequest.AfterId"/> page, whether more arrived than fit, meaning there
/// is a gap between this page and what the caller already has.
/// </param>
public record LogEntryPageDto(IReadOnlyList<LogEntryDto> Items, bool HasMore);

/// <summary>One stored event, with its properties and the message split for display.</summary>
/// <param name="Id">The entry id. It only grows, and it is the paging cursor.</param>
/// <param name="Timestamp">When the event occurred, stored as UTC.</param>
/// <param name="Level">The severity.</param>
/// <param name="Message">The rendered message.</param>
/// <param name="MessageTemplate">The original template. Empty when the logger had none.</param>
/// <param name="Exception">The exception text, or <see langword="null"/> when there was none.</param>
/// <param name="Properties">The structured properties, ordered by name ignoring case.</param>
/// <param name="Segments">The rendered message split into literal text and property values.</param>
public record LogEntryDto(
    long Id,
    DateTime Timestamp,
    LogVueLevel Level,
    string Message,
    string MessageTemplate,
    string? Exception,
    IReadOnlyList<LogPropertyDto> Properties,
    IReadOnlyList<MessageSegment> Segments)
{
    /// <summary>The <c>SourceContext</c> property, or <see langword="null"/> when the event has none. The name match is case-sensitive.</summary>
    public string? SourceContext => Properties.FirstOrDefault(p => p.Name == "SourceContext")?.Value;
}

/// <summary>One structured property, already rendered as text.</summary>
/// <param name="Name">The property name.</param>
/// <param name="Value">The rendered value, or <see langword="null"/> when the property itself was null.</param>
public record LogPropertyDto(string Name, string? Value);

/// <summary>How many entries one level contributed.</summary>
/// <param name="Level">The severity.</param>
/// <param name="Count">The number of entries. Zero when the level had none.</param>
public record LevelCountDto(LogVueLevel Level, long Count);

/// <summary>How much is stored, and which database is holding it.</summary>
/// <param name="TotalCount">The number of entries.</param>
/// <param name="OldestUtc">The timestamp of the oldest entry, or <see langword="null"/> when the store is empty.</param>
/// <param name="NewestUtc">The timestamp of the newest entry, or <see langword="null"/> when the store is empty.</param>
/// <param name="ProviderName">The database provider name, such as Sqlite or SqlServer.</param>
public record LogStoreSummaryDto(long TotalCount, DateTime? OldestUtc, DateTime? NewestUtc, string ProviderName);

/// <summary>
/// One window of the log store, shaped for the overview. <see cref="PreviousLevels"/> is the same
/// length of time immediately before <see cref="FromUtc"/>, so a tile can say whether errors are
/// rising. It is null for an open-ended window, which has no "previous" to compare with.
/// </summary>
/// <param name="FromUtc">The start of the window, inclusive.</param>
/// <param name="ToUtc">The end of the window. When it is not after the start, the service moves it one minute later.</param>
/// <param name="Bucket">How wide each volume point is. It widens so the chart stays at or under 160 points.</param>
/// <param name="Levels">Entries per level in this window. Every level is present.</param>
/// <param name="PreviousLevels">The same counts for the previous window, or <see langword="null"/> when there is no start time to measure from.</param>
/// <param name="ExceptionCount">Entries in this window that stored an exception.</param>
/// <param name="PreviousExceptionCount">The same count for the previous window, or <see langword="null"/> when there is no previous window.</param>
/// <param name="Volume">The counts over time. A level with no events in a bucket is present with zero.</param>
/// <param name="TopSources">The noisiest source contexts, at most eight.</param>
/// <param name="TopTemplates">The noisiest message templates, at most eight.</param>
public sealed record LogInsightsDto(
    DateTime FromUtc,
    DateTime ToUtc,
    TimeSpan Bucket,
    IReadOnlyList<LevelCountDto> Levels,
    IReadOnlyList<LevelCountDto>? PreviousLevels,
    long ExceptionCount,
    long? PreviousExceptionCount,
    IReadOnlyList<LogVolumePointDto> Volume,
    IReadOnlyList<LogNameCountDto> TopSources,
    IReadOnlyList<LogNameCountDto> TopTemplates);

/// <summary>Counts per level for one bucket. Levels with no events are present and zero.</summary>
/// <param name="BucketUtc">The start of the bucket, as UTC.</param>
/// <param name="Levels">The counts. Every level is present.</param>
public sealed record LogVolumePointDto(DateTime BucketUtc, IReadOnlyList<LevelCountDto> Levels);

/// <summary>A source, template, or other name, with how often it occurred.</summary>
/// <param name="Name">The source context or the message template. Entries with no source, and templates that are empty, are left out of these lists.</param>
/// <param name="Count">How many entries had this name.</param>
public sealed record LogNameCountDto(string Name, long Count);
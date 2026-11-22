namespace LogVue.Services.LogEntries;

/// <summary>
/// Reads and deletes stored events. A database that cannot be reached returns unavailable, with the
/// operation named in the message, instead of throwing. A query that does not parse returns invalid.
/// </summary>
public interface ILogEntryService
{
    /// <summary>
    /// One page of entries, newest first by id. The page size is clamped to between 1 and 1000.
    /// Returns invalid with the parser's message when the query cannot be understood.
    /// </summary>
    /// <param name="request">The filter and the cursor. <see cref="LogEntrySearchRequest.BeforeId"/> pages downward. <see cref="LogEntrySearchRequest.AfterId"/> returns what arrived since that id.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The page. One extra row is read to decide whether another page remains.</returns>
    Task<Result<LogEntryPageDto>> SearchAsync(
        LogEntrySearchRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Entries per level for everything else in <paramref name="filter"/>. The level criterion
    /// itself is ignored, so the counts beside each level stay put as levels are toggled.
    /// Every level is present, with zero when nothing matched.
    /// </summary>
    /// <param name="filter">The query, exception flag, and time range. Levels on it are ignored.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The counts, most severe first.</returns>
    Task<Result<IReadOnlyList<LevelCountDto>>> GetLevelCountsAsync(
        LogFilter filter,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// How many entries are stored, and the timestamps of the oldest and newest. The ends of the id
    /// sequence are used, so the timestamp column is not scanned.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The totals. Both timestamps are <see langword="null"/> when the store is empty.</returns>
    Task<Result<LogStoreSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts, a time series, and the noisiest sources and templates for <paramref name="filter"/>.
    /// The overview's charts are drawn from this rather than from a page of entries.
    /// A filter with no start time begins at the oldest matching event. The previous window is filled
    /// only when the filter has a start time, and it is the same length of time immediately before that start.
    /// </summary>
    /// <param name="filter">The query, levels, exception flag, and time range.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The overview. Volume points include levels that had no events, with a count of zero.</returns>
    Task<Result<LogInsightsDto>> GetInsightsAsync(LogFilter filter, CancellationToken cancellationToken = default);

    /// <summary>How many entries <see cref="DeleteMatchingAsync"/> would remove. An empty filter counts the whole store.</summary>
    /// <param name="filter">The query, levels, exception flag, and time range.</param>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The count.</returns>
    Task<Result<long>> CountMatchingAsync(LogFilter filter, CancellationToken cancellationToken = default);

    /// <summary>Deletes one entry and, through the foreign key, its properties.</summary>
    /// <param name="id">The entry id.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>
    /// Success, forbidden when the dashboard is read-only, or not found with the message
    /// "Entry {id} was not found. It may already have been deleted."
    /// </returns>
    Task<Result> DeleteAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Deletes every entry matching <paramref name="filter"/>. An empty filter deletes everything.</summary>
    /// <param name="filter">The query, levels, exception flag, and time range.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>How many entries were deleted, or forbidden when the dashboard is read-only.</returns>
    Task<Result<int>> DeleteMatchingAsync(LogFilter filter, CancellationToken cancellationToken = default);

    /// <summary>Deletes entries whose timestamp is strictly before <paramref name="cutoffUtc"/>.</summary>
    /// <param name="cutoffUtc">The cutoff. A local time is converted to UTC. An unspecified time is treated as UTC.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>How many entries were deleted, or forbidden when the dashboard is read-only.</returns>
    Task<Result<int>> DeleteOlderThanAsync(DateTime cutoffUtc, CancellationToken cancellationToken = default);
}
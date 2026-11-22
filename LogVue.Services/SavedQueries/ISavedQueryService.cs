namespace LogVue.Services.SavedQueries;

/// <summary>Named queries the dashboard can run again. Names are unique.</summary>
public interface ISavedQueryService
{
    /// <summary>Every saved query, ordered by name.</summary>
    /// <param name="cancellationToken">A token that can cancel the query.</param>
    /// <returns>The saved queries. The list is empty when none have been saved.</returns>
    Task<Result<IReadOnlyList<SavedQueryDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves a query, replacing any existing one with the same name. The query must parse, so a
    /// saved query can always be run. Replacing a query keeps its original created time.
    /// </summary>
    /// <param name="request">The name and the query text. Both are trimmed.</param>
    /// <param name="cancellationToken">A token that can cancel the write.</param>
    /// <returns>
    /// The saved query. Forbidden when the dashboard is read-only. Invalid when the name or query is
    /// empty or too long, or when the query does not parse. An empty name says "Give the query a name."
    /// An empty query says "There is no query to save."
    /// </returns>
    Task<Result<SavedQueryDto>> SaveAsync(SaveQueryRequest request, CancellationToken cancellationToken = default);

    /// <summary>Deletes one saved query.</summary>
    /// <param name="id">The query id.</param>
    /// <param name="cancellationToken">A token that can cancel the delete.</param>
    /// <returns>Success, forbidden when the dashboard is read-only, or not found with the message "Saved query {id} was not found."</returns>
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
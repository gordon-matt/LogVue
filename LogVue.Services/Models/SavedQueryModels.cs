namespace LogVue.Models;

/// <summary>A named query the dashboard can run again.</summary>
/// <param name="Id">The query id.</param>
/// <param name="Name">The name shown in the list. Names are unique.</param>
/// <param name="Query">The query text. It parsed when it was saved.</param>
/// <param name="CreatedAt">When the query was first saved, as UTC. Replacing the text does not change this.</param>
public record SavedQueryDto(int Id, string Name, string Query, DateTime CreatedAt);

/// <summary>Saving under a name that already exists replaces that query.</summary>
public record SaveQueryRequest
{
    /// <summary>The name shown in the list. It is trimmed, required, and at most 128 characters.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>The query text. It is trimmed, required, at most 4000 characters, and must parse.</summary>
    public string Query { get; init; } = string.Empty;
}
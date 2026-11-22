namespace LogVue.Services.Query;

/// <summary>
/// Builds query text for the dashboard, so conditions added by clicking always parse.
/// </summary>
public static class LogQueryText
{
    /// <summary>
    /// <c>Name = 'value'</c>, or <c>Name != 'value'</c> when <paramref name="exclude"/> is set,
    /// with quotes and backslashes in the value escaped.
    /// </summary>
    /// <param name="field">The field or property name.</param>
    /// <param name="value">The value to match. <see langword="null"/> is written as an empty string.</param>
    /// <param name="exclude"><see langword="true"/> writes <c>!=</c>.</param>
    /// <returns>The condition.</returns>
    public static string Condition(string field, string? value, bool exclude = false) =>
        $"{field} {(exclude ? "!=" : "=")} {Quote(value ?? string.Empty)}";

    /// <summary>
    /// Narrows <paramref name="query"/> by <paramref name="condition"/>. Plain search text can't be
    /// combined with an expression, so it is replaced rather than producing a query that fails
    /// to parse. An expression that contains <c> or </c> is wrapped in parentheses first, because
    /// <c>and</c> binds more tightly.
    /// </summary>
    /// <param name="query">The query already applied. Blank or plain text is replaced by the condition.</param>
    /// <param name="condition">The condition to add, already quoted.</param>
    /// <returns>The combined query.</returns>
    public static string And(string? query, string condition)
    {
        if (string.IsNullOrWhiteSpace(query) || !LogQueryParser.IsExpression(query))
        {
            return condition;
        }

        string trimmed = query.Trim();

        // AND binds tighter than OR, so an OR expression needs parentheses to stay a unit.
        return trimmed.Contains(" or ", StringComparison.OrdinalIgnoreCase)
            ? $"({trimmed}) and {condition}"
            : $"{trimmed} and {condition}";
    }

    /// <summary>Wraps a value in single quotes. A backslash or a quote inside the value is escaped.</summary>
    /// <param name="value">The value to quote.</param>
    /// <returns>The quoted text.</returns>
    public static string Quote(string value) =>
        $"'{value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("'", "\\'", StringComparison.Ordinal)}'";
}
namespace LogVue.Models;

/// <summary>
/// Specifies the message segment kind.
/// </summary>
public enum MessageSegmentKind
{
    /// <summary>Literal text from the template.</summary>
    Text,

    /// <summary>A property value that is not a number or a structure.</summary>
    String,

    /// <summary>A property value that parses as a number.</summary>
    Number,

    /// <summary>A property value that looks like a structure: it starts with <c>[</c> or <c>{</c>, or contains <c> { </c>.</summary>
    Value,
}

/// <summary>
/// A run of a rendered message, tagged so the dashboard can colour property values apart from
/// the template's literal text.
/// </summary>
/// <param name="Text">The text to show.</param>
/// <param name="Kind">How to colour it.</param>
/// <param name="PropertyName">The property this value came from, or <see langword="null"/> for literal text.</param>
public sealed record MessageSegment(string Text, MessageSegmentKind Kind, string? PropertyName = null)
{
    /// <summary>
    /// Splits a template into literal text and property values. An empty template returns one text
    /// segment holding <paramref name="fallbackMessage"/>. A hole whose property is missing or empty stays as the raw template text.
    /// A format such as <c>0.00</c> is applied again to a stored number or date, using the current culture.
    /// </summary>
    /// <param name="template">The message template.</param>
    /// <param name="properties">The stored properties. The first value for a name wins, and the name match is case-sensitive.</param>
    /// <param name="fallbackMessage">The rendered message, used when there is no template.</param>
    /// <returns>The segments, in template order.</returns>
    public static IReadOnlyList<MessageSegment> Parse(
        string template,
        IReadOnlyList<LogPropertyDto> properties,
        string fallbackMessage)
    {
        if (string.IsNullOrEmpty(template))
        {
            return [new MessageSegment(fallbackMessage, MessageSegmentKind.Text)];
        }

        var values = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var property in properties)
        {
            values.TryAdd(property.Name, property.Value);
        }

        var segments = new List<MessageSegment>();

        foreach (var token in MessageTemplate.Tokenize(template))
        {
            if (!token.IsProperty)
            {
                if (token.Text.Length > 0)
                {
                    segments.Add(new MessageSegment(token.Text, MessageSegmentKind.Text));
                }

                continue;
            }

            if (token.Name is not null
                && values.TryGetValue(token.Name, out string? value)
                && !string.IsNullOrEmpty(value))
            {
                segments.Add(new MessageSegment(ApplyFormat(value, token.Format), Classify(value), token.Name));
                continue;
            }

            segments.Add(new MessageSegment(token.Text, MessageSegmentKind.Text));
        }

        return segments;
    }

    /// <summary>
    /// Re-applies a template's format specifier, such as <c>{Elapsed:0.00}</c>, to the stored value,
    /// which is kept unformatted so that queries compare against the real number. Uses the current
    /// culture, as Serilog does when it renders the message.
    /// </summary>
    private static string ApplyFormat(string value, string? format)
    {
        if (string.IsNullOrEmpty(format))
        {
            return value;
        }

        try
        {
            if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal number))
            {
                return number.ToString(format, CultureInfo.CurrentCulture);
            }

            if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date))
            {
                return date.ToString(format, CultureInfo.CurrentCulture);
            }
        }
        catch (FormatException)
        {
            // A specifier the type doesn't understand; Serilog falls back to the raw value too.
        }

        return value;
    }

    private static MessageSegmentKind Classify(string value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _)
            ? MessageSegmentKind.Number
            : value is ['[', .., ']'] or ['{', .., '}'] || value.Contains(" { ", StringComparison.Ordinal)
                ? MessageSegmentKind.Value
                : MessageSegmentKind.String;
}
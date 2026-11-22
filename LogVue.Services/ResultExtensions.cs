namespace LogVue.Services;

/// <summary>
/// Converts a failed result between value types while preserving why it failed.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Whether the status is success, created, or no content.</summary>
    /// <param name="result">The result to test.</param>
    /// <returns><see langword="true"/> for those three statuses.</returns>
    public static bool IsSuccessStatus(this IResult result) =>
        result.Status is ResultStatus.Ok or ResultStatus.Created or ResultStatus.NoContent;

    /// <summary>
    /// Re-shapes a failed <paramref name="result"/> as a <see cref="Result{TTo}"/>, carrying the
    /// status, error messages and validation errors across. Throws on a success, since there
    /// would be no value to carry.
    /// </summary>
    /// <typeparam name="TTo">The value type of the result this becomes.</typeparam>
    /// <param name="result">The failed result.</param>
    /// <returns>A failed result of the new type, with the same status.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="result"/> is a success.</exception>
    public static Result<TTo> To<TTo>(this IResult result)
    {
        if (result.IsSuccessStatus())
        {
            throw new InvalidOperationException(
                $"{nameof(To)} propagates failures; a successful result cannot be converted to " +
                $"Result<{typeof(TTo).Name}> without a projection.");
        }

        string[] errors = result.Errors?.ToArray() ?? [];

        return result.Status switch
        {
            ResultStatus.NotFound => Result<TTo>.NotFound(errors),
            ResultStatus.Forbidden => Result<TTo>.Forbidden(errors),
            ResultStatus.Unauthorized => Result<TTo>.Unauthorized(errors),
            ResultStatus.Invalid => Result<TTo>.Invalid([.. result.ValidationErrors ?? []]),
            ResultStatus.Conflict => Result<TTo>.Conflict(errors),
            ResultStatus.Unavailable => Result<TTo>.Unavailable(errors),
            ResultStatus.CriticalError => Result<TTo>.CriticalError(errors),
            _ => Result<TTo>.Error(new ErrorList(errors)),
        };
    }

    /// <summary>
    /// Re-shapes <paramref name="result"/> as a <see cref="Result"/>. A success stays a success.
    /// A failure keeps its status, error messages, and validation errors.
    /// </summary>
    /// <param name="result">The result to re-shape.</param>
    /// <returns>A result with no value.</returns>
    public static Result ToVoid(this IResult result)
    {
        if (result.IsSuccessStatus())
        {
            return Result.Success();
        }

        string[] errors = result.Errors?.ToArray() ?? [];

        return result.Status switch
        {
            ResultStatus.NotFound => Result.NotFound(errors),
            ResultStatus.Forbidden => Result.Forbidden(errors),
            ResultStatus.Unauthorized => Result.Unauthorized(errors),
            ResultStatus.Invalid => Result.Invalid([.. result.ValidationErrors ?? []]),
            ResultStatus.Conflict => Result.Conflict(errors),
            ResultStatus.Unavailable => Result.Unavailable(errors),
            ResultStatus.CriticalError => Result.CriticalError(errors),
            _ => Result.Error(new ErrorList(errors)),
        };
    }

    /// <summary>
    /// The message to surface to a user, falling back to a status-appropriate default so the UI
    /// never renders an empty alert. The first error is used, then the first validation message.
    /// </summary>
    /// <param name="result">The result to describe.</param>
    /// <returns>
    /// The stored message, or a default such as "That entry no longer exists.", "The dashboard is read-only.",
    /// or "The log store is temporarily unavailable."
    /// </returns>
    public static string GetDisplayMessage(this IResult result)
    {
        string? first = result.Errors?.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(first))
        {
            return first;
        }

        var validation = result.ValidationErrors?.FirstOrDefault();
        return validation is not null && !string.IsNullOrWhiteSpace(validation.ErrorMessage)
            ? validation.ErrorMessage
            : result.Status switch
            {
                ResultStatus.NotFound => "That entry no longer exists.",
                ResultStatus.Forbidden => "The dashboard is read-only.",
                ResultStatus.Conflict => "That conflicts with something that already exists.",
                ResultStatus.Invalid => "Some of the values supplied were not valid.",
                ResultStatus.Unavailable => "The log store is temporarily unavailable.",
                _ => "Something went wrong. Please try again.",
            };
    }
}
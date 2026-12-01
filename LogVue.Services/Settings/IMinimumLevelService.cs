namespace LogVue.Services.Settings;

/// <summary>
/// The minimum level LogVue stores. A change applies to the next event without a restart.
/// </summary>
public interface IMinimumLevelService
{
    /// <summary>The lowest level stored right now.</summary>
    LogVueLevel Current { get; }

    /// <summary>Changes the level for the next event. The host does not restart.</summary>
    /// <param name="level">The new minimum level. A value that is not a defined level is rejected.</param>
    /// <returns>
    /// Success, forbidden when the dashboard is read-only, or invalid with the message
    /// "'{level}' is not a log level."
    /// </returns>
    Result Set(LogVueLevel level);
}

/// <summary>
/// Applies the dashboard's level picker to the registered level gate. Scoped, so the rejection
/// message uses the caller's localizer. The level itself stays on the singleton gate.
/// </summary>
public sealed class MinimumLevelService(
    ILogger<MinimumLevelService> logger,
    IOptions<LogVueOptions> options,
    ILogLevelGate levels,
    IStringLocalizer localizer) : IMinimumLevelService
{
    /// <inheritdoc/>
    public LogVueLevel Current => levels.Current;

    /// <inheritdoc/>
    public Result Set(LogVueLevel level)
    {
        if (options.Value.ReadOnly)
        {
            return Result.Forbidden();
        }

        if (!Enum.IsDefined(level))
        {
            return Result.Invalid(new ValidationError(nameof(level), localizer[LogVueStrings.Errors.NotALevel, level]));
        }

        var previous = levels.Current;
        levels.Set(level);

        logger.LogInformation("LogVue minimum level changed from {Previous} to {Current}", previous, level);

        return Result.Success();
    }
}
using Serilog.Core;

namespace LogVue.Providers.Serilog;

/// <summary>
/// A level gate backed by a Serilog switch, so the dashboard picker and
/// <c>MinimumLevel.ControlledBy</c> stay on the same value.
/// </summary>
public sealed class SerilogLogLevelGate(LoggingLevelSwitch levelSwitch) : ILogLevelGate
{
    /// <inheritdoc/>
    public LogVueLevel Current => LogVueSerilogLevel.FromSerilog(levelSwitch.MinimumLevel);

    /// <inheritdoc/>
    public event Action<LogVueLevel>? Changed;

    /// <summary>Writes the level to the Serilog switch. An unchanged level does not raise <see cref="ILogLevelGate.Changed"/>.</summary>
    /// <param name="level">The new minimum level. Its integer value is the Serilog level.</param>
    public void Set(LogVueLevel level)
    {
        var serilogLevel = LogVueSerilogLevel.ToSerilog(level);

        if (levelSwitch.MinimumLevel == serilogLevel)
        {
            return;
        }

        levelSwitch.MinimumLevel = serilogLevel;
        Changed?.Invoke(level);
    }
}
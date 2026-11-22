namespace LogVue.Providers;

/// <summary>
/// Level stored for an event. The integer values match Serilog's <c>LogEventLevel</c> and
/// <c>Microsoft.Extensions.Logging.LogLevel</c> from Trace through Critical, so rows written by
/// either provider stay comparable and existing databases stay valid.
/// </summary>
public enum LogVueLevel
{
    /// <summary>The most detailed level. The value is 0, the same number as Trace.</summary>
    Verbose = 0,

    /// <summary>Diagnostic detail. The value is 1.</summary>
    Debug = 1,

    /// <summary>Normal operation. The value is 2, and it is the level stored when the host starts.</summary>
    Information = 2,

    /// <summary>Something unexpected that did not fail the operation. The value is 3.</summary>
    Warning = 3,

    /// <summary>A failed operation. The value is 4.</summary>
    Error = 4,

    /// <summary>A failure the process cannot continue past. The value is 5, the same number as Critical.</summary>
    Fatal = 5,
}
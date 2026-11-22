namespace LogVue;

/// <summary>Dashboard and storage settings. Every value has a default.</summary>
public sealed class LogVueOptions
{
    /// <summary>The configuration section name. The value is <c>LogVue</c>.</summary>
    public const string SectionName = "LogVue";

    /// <summary>The browser tab title used when <see cref="Title"/> is left alone. The value is <c>LogVue</c>.</summary>
    public const string DefaultTitle = "LogVue";

    /// <summary>Browser tab title. The header logo and name come from the host's shell branding.</summary>
    public string Title { get; set; } = DefaultTitle;

    /// <summary>Where the dashboard is mounted. Requests under this path are not logged by LogVue.</summary>
    public string BasePath { get; set; } = "/logvue";

    /// <summary>
    /// Theme area for this document. Null uses the default area, so the dashboard follows the public site.
    /// Set <c>Admin</c> when LogVue is the back office: it is mounted at <see cref="BasePath"/>,
    /// not under <c>/Admin</c>, and should still share that area's saved theme.
    /// </summary>
    public string? Area { get; set; }

    /// <summary>
    /// Which shared menu this document shows. <c>Admin</c> is the usual back office menu.
    /// An empty string is the menu built without a name. Nothing is drawn when that menu was never built.
    /// </summary>
    public string MenuName { get; set; } = "Admin";

    /// <summary>Entries fetched per scroll step.</summary>
    public int PageSize { get; set; } = 100;

    /// <summary>
    /// Lowest level stored when the host starts. The dashboard picker changes the live level after
    /// that. A Serilog host that wants the picker to govern every sink calls
    /// <c>AddLogVueSerilog</c> with its own <c>LoggingLevelSwitch</c>.
    /// </summary>
    public LogVueLevel MinimumLevel { get; set; } = LogVueLevel.Information;

    /// <summary>
    /// When <see langword="true"/>, <c>ILogger</c> calls are stored. The provider is still registered when this is
    /// <see langword="false"/>; it then accepts nothing. Turn it off when events already arrive through the Serilog
    /// sink, which would otherwise store each event twice.
    /// </summary>
    public bool UseLoggerProvider { get; set; } = true;

    /// <summary>Hides and refuses deleting entries and changing the minimum level.</summary>
    public bool ReadOnly { get; set; }

    /// <summary>
    /// Applies LogVue's migrations at startup. Turn off when schema changes go through a
    /// deployment pipeline instead; the dashboard then assumes the tables already exist.
    /// </summary>
    public bool AutoMigrate { get; set; } = true;

    /// <summary>Entries older than this many days are deleted automatically. Zero keeps everything.</summary>
    public int RetentionDays { get; set; }

    /// <summary>
    /// How long to wait between retention passes. The first pass runs as soon as the database is ready.
    /// The default is one hour. A value of <see cref="RetentionDays"/> at or below zero means retention never runs.
    /// </summary>
    public TimeSpan RetentionInterval { get; set; } = TimeSpan.FromHours(1);

    /// <summary>
    /// Skips events raised while serving the dashboard itself, so browsing the logs doesn't
    /// fill them with requests for the logs.
    /// </summary>
    public bool IgnoreDashboardRequests { get; set; } = true;

    /// <summary>Most events written in one database round trip.</summary>
    public int BatchSizeLimit { get; set; } = 500;

    /// <summary>How long events wait in memory before being written.</summary>
    public TimeSpan BatchPeriod { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Events held in memory while the database is slow or unavailable. The oldest are dropped beyond this.
    /// The limit is read when the queue is created, and a value below 1 is treated as 1.
    /// </summary>
    public int QueueLimit { get; set; } = 100_000;

    /// <summary>How often the dashboard checks for new entries while live tail is on.</summary>
    public TimeSpan LiveRefreshInterval { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>Applied to deletes, which can touch millions of rows on a large table.</summary>
    public int DeleteCommandTimeoutSeconds { get; set; } = 300;
}
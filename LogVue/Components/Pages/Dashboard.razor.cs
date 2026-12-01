using System.Globalization;
using LogVue.Services.LogEntries;
using LogVue.Services.Query;
using LogVue.Services.Settings;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.JSInterop;

namespace LogVue.Components.Pages;

/// <summary>
/// The overview at the dashboard root: counts, a volume chart, and the noisiest sources and templates.
/// </summary>
public partial class Dashboard : IAsyncDisposable
{
    private static readonly LogVueLevel[] TileLevels =
    [
        LogVueLevel.Fatal,
        LogVueLevel.Error,
        LogVueLevel.Warning,
        LogVueLevel.Information,
    ];

    private DashboardFilter filter = new();
    private LogInsightsDto? insights;
    private LogStoreSummaryDto? summary;
    private bool isLoading;
    private string? loadError;
    private bool leaving;
    private TimeDisplay time = TimeDisplay.Utc;
    private TimeDisplay browserTime = TimeDisplay.Utc;
    private bool showUtc;
    private LogVueLevel minimumLevel;
    private CancellationTokenSource? loadCancellation;
    private DotNetObjectReference<Dashboard>? selfReference;
    private bool disposed;

    [Inject]
    private ILogEntryService LogEntries { get; set; } = default!;

    [Inject]
    private IMinimumLevelService MinimumLevel { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IJSRuntime Js { get; set; } = default!;

    [Inject]
    private TimeProvider Clock { get; set; } = default!;

    private DateTime UtcNow => Clock.GetUtcNow().UtcDateTime;

    private long Total => insights?.Levels.Sum(l => l.Count) ?? 0;

    private IReadOnlyList<string> VolumeLabels =>
        insights is null ? [] : [.. insights.Volume.Select(p => BucketLabel(p.BucketUtc))];

    private string WindowCaption
    {
        get
        {
            if (insights is null)
            {
                return filter.Range.Label;
            }

            string count = Total.ToString("N0", CultureInfo.CurrentCulture);
            string events = Total == 1 ? T[LogVueStrings.Dash.Event] : T[LogVueStrings.Dash.Events];
            return $"{RangeText.Label(T, filter.Range)} · {count} {events} · {Rate(Total)}";
        }
    }

    private string BucketCaption
    {
        get
        {
            if (insights is not { } data)
            {
                return "";
            }

            var bucket = data.Bucket;

            if (bucket < TimeSpan.FromMinutes(2))
            {
                return T[LogVueStrings.Dash.EachMinute];
            }

            return bucket < TimeSpan.FromHours(1)
                ? (string)T[LogVueStrings.Dash.EveryMinutes, (int)bucket.TotalMinutes]
                : bucket < TimeSpan.FromHours(2)
                ? (string)T[LogVueStrings.Dash.EachHour]
                : bucket < TimeSpan.FromDays(1)
                ? (string)T[LogVueStrings.Dash.EveryHours, (int)bucket.TotalHours]
                : bucket < TimeSpan.FromDays(2)
                ? (string)T[LogVueStrings.Dash.EachDay]
                : (string)(bucket < TimeSpan.FromDays(8) ? T[LogVueStrings.Dash.EachWeek] : T[LogVueStrings.Dash.EachMonth]);
        }
    }

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        var parsed = DashboardFilter.FromUri(Navigation.Uri);

        // Bookmarks from when this address was the search page still carry a query or a level.
        if (!string.IsNullOrWhiteSpace(parsed.Query) || parsed.Levels.Count > 0 || parsed.ExceptionsOnly)
        {
            leaving = true;
            Navigation.NavigateTo(LogsHref(parsed), replace: true);
            return;
        }

        filter = ReadFilter(Navigation.Uri);
        minimumLevel = MinimumLevel.Current;
        selfReference = DotNetObjectReference.Create(this);
        Navigation.LocationChanged += OnLocationChanged;
    }

    /// <inheritdoc/>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender || leaving)
        {
            return;
        }

        var preferences = await Js.InvokeAsync<BrowserPreferences>("logVue.init", selfReference);
        browserTime = TimeDisplay.ForBrowser(preferences.TimeZone);
        showUtc = preferences.Utc;
        time = showUtc ? TimeDisplay.Utc : browserTime;

        await RefreshAsync();
    }

    private async void OnLocationChanged(object? sender, LocationChangedEventArgs e)
    {
        // NavigationManager is app-wide, so this also runs while the page is going away.
        // Loading after dispose cancels a token source that has already been disposed.
        if (disposed)
        {
            return;
        }

        filter = ReadFilter(e.Location);
        await InvokeAsync(LoadAsync);
    }

    private void ApplyFilter(DashboardFilter next) =>
        Navigation.NavigateTo(next.ToUri(Navigation, includeAllRange: true));

    private async Task RefreshAsync() => await Task.WhenAll(LoadAsync(), LoadSummaryAsync());

    private async Task LoadAsync()
    {
        if (disposed)
        {
            return;
        }

        loadCancellation?.Cancel();
        loadCancellation?.Dispose();
        loadCancellation = new CancellationTokenSource();
        var cancellationToken = loadCancellation.Token;

        isLoading = true;
        StateHasChanged();

        try
        {
            var result = await LogEntries.GetInsightsAsync(filter.ToLogFilter(UtcNow), cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            if (result.IsSuccess)
            {
                insights = result.Value;
                loadError = null;
            }
            else
            {
                insights = null;
                loadError = result.GetDisplayMessage();
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        finally
        {
            isLoading = false;
        }

        if (!disposed)
        {
            StateHasChanged();
        }
    }

    private async Task LoadSummaryAsync()
    {
        var result = await LogEntries.GetSummaryAsync();
        summary = result.IsSuccess ? result.Value : summary;
        StateHasChanged();
    }

    private async Task ToggleUtcAsync()
    {
        showUtc = !showUtc;
        time = showUtc ? TimeDisplay.Utc : browserTime;
        await Js.InvokeVoidAsync("logVue.setUtc", showUtc);
    }

    /// <summary>A missing range means the default window. <c>range=all</c> is an explicit choice.</summary>
    private static DashboardFilter ReadFilter(string uri)
    {
        var filter = DashboardFilter.FromUri(uri);
        bool hasRange = QueryHelpers.ParseQuery(new Uri(uri).Query).ContainsKey("range");
        return hasRange ? filter : filter with { Range = TimeRange.Find("24h") };
    }

    private string LogsHref(DashboardFilter next)
    {
        string withQuery = next.ToUri(Navigation, includeAllRange: true);
        int queryIndex = withQuery.IndexOf('?', StringComparison.Ordinal);
        string query = queryIndex >= 0 ? withQuery[queryIndex..] : string.Empty;
        return "logs" + query;
    }

    private string LevelHref(LogVueLevel level) =>
        LogsHref(filter with { Levels = new HashSet<LogVueLevel> { level }, Query = null, ExceptionsOnly = false });

    private string ExceptionsHref() =>
        LogsHref(filter with { Levels = new HashSet<LogVueLevel>(), Query = null, ExceptionsOnly = true });

    private string TemplateHref(string template) =>
        LogsHref(filter with
        {
            Query = LogQueryText.Condition("MessageTemplate", template),
            Levels = new HashSet<LogVueLevel>(),
            ExceptionsOnly = false,
        });

    private long CountOf(LogVueLevel level) =>
        insights?.Levels.FirstOrDefault(l => l.Level == level)?.Count ?? 0;

    private long? PreviousCount(LogVueLevel level) =>
        insights?.PreviousLevels?.FirstOrDefault(l => l.Level == level)?.Count;

    private string BucketLabel(DateTime utc)
    {
        var local = time.ToDisplay(utc);
        var span = insights is null ? TimeSpan.Zero : insights.ToUtc - insights.FromUtc;

        return insights?.Bucket >= TimeSpan.FromDays(28)
            ? local.ToString("MMM yyyy", CultureInfo.InvariantCulture)
            : insights?.Bucket >= TimeSpan.FromDays(1)
            ? local.ToString("d MMM", CultureInfo.InvariantCulture)
            : span > TimeSpan.FromDays(1)
            ? local.ToString("d MMM HH:mm", CultureInfo.InvariantCulture)
            : local.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    private string Rate(long count)
    {
        if (insights is null)
        {
            return "";
        }

        var span = insights.ToUtc - insights.FromUtc;

        return span.TotalHours >= 48
            ? (string)T[LogVueStrings.Dash.PerDay, $"{count / Math.Max(span.TotalDays, 1):0.#}"]
            : span.TotalMinutes >= 180
            ? (string)T[LogVueStrings.Dash.PerHour, $"{count / Math.Max(span.TotalHours, 1):0.#}"]
            : (string)T[LogVueStrings.Dash.PerMinute, $"{count / Math.Max(span.TotalMinutes, 1):0.#}"];
    }

    private string? Delta(long current, long? previous)
    {
        if (previous is not long before)
        {
            return null;
        }

        if (before == 0 && current == 0)
        {
            return T[LogVueStrings.Dash.NoChange];
        }

        if (before == 0)
        {
            return T[LogVueStrings.Dash.NonePrevious];
        }

        double percent = (current - before) * 100d / before;
        string arrow = percent > 0.5 ? "↑" : percent < -0.5 ? "↓" : "→";
        return T[LogVueStrings.Dash.VsPrevious, arrow, $"{Math.Abs(percent):0}"];
    }

    private static string DeltaClass(long current, long? previous, bool increaseIsBad)
    {
        if (previous is not long before || before == 0 || current == before)
        {
            return "lv-muted";
        }

        bool increased = current > before;
        return increased == increaseIsBad ? "lv-text-danger" : "lv-text-good";
    }

    private static bool IncreaseIsBad(LogVueLevel level) =>
        level is LogVueLevel.Fatal or LogVueLevel.Error or LogVueLevel.Warning;

    /// <summary>Present so the page script can call it. The overview does not use keyboard shortcuts, so the key is ignored.</summary>
    /// <param name="key">The key the browser reported.</param>
    [JSInvokable]
    public void OnShortcut(string key) => _ = key;

    /// <summary>Stops listening for address changes and cancels the load.</summary>
    /// <returns>A completed task.</returns>
    public async ValueTask DisposeAsync()
    {
        disposed = true;
        Navigation.LocationChanged -= OnLocationChanged;
        loadCancellation?.Cancel();
        loadCancellation?.Dispose();
        selfReference?.Dispose();
        await ValueTask.CompletedTask;
    }

    private sealed record BrowserPreferences(string? TimeZone, bool Utc);
}
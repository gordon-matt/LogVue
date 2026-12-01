namespace LogVue.Services.Localization;

/// <summary>
/// Catalog keys for the dashboard. Each value is a key, not the English text.
/// The invariant text lives in <see cref="LanguagePackInvariant"/>.
/// </summary>
public static class LogVueStrings
{
    /// <summary>Key prefix. The value is <c>LogVue/</c>.</summary>
    public const string Prefix = "LogVue/";

    /// <summary>Shared menu and the section links.</summary>
    public static class Nav
    {
        /// <summary>Catalog key <c>LogVue/Nav.Title</c>.</summary>
        public const string Title = Prefix + "Nav.Title";

        /// <summary>Catalog key <c>LogVue/Nav.Overview</c>.</summary>
        public const string Overview = Prefix + "Nav.Overview";

        /// <summary>Catalog key <c>LogVue/Nav.Logs</c>.</summary>
        public const string Logs = Prefix + "Nav.Logs";

        /// <summary>Catalog key <c>LogVue/Nav.Sections</c>.</summary>
        public const string Sections = Prefix + "Nav.Sections";

        /// <summary>Catalog key <c>LogVue/Nav.Filters</c>.</summary>
        public const string Filters = Prefix + "Nav.Filters";
    }

    /// <summary>The document shell and the boot screen.</summary>
    public static class Shell
    {
        /// <summary>Catalog key <c>LogVue/Shell.Loading</c>.</summary>
        public const string Loading = Prefix + "Shell.Loading";

        /// <summary>Catalog key <c>LogVue/Shell.CouldNotLoad</c>.</summary>
        public const string CouldNotLoad = Prefix + "Shell.CouldNotLoad";
    }

    /// <summary>Words used on more than one screen.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>LogVue/Common.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Common.Cancel";

        /// <summary>Catalog key <c>LogVue/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>LogVue/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>LogVue/Common.Close</c>.</summary>
        public const string Close = Prefix + "Common.Close";

        /// <summary>Catalog key <c>LogVue/Common.Copy</c>.</summary>
        public const string Copy = Prefix + "Common.Copy";

        /// <summary>Catalog key <c>LogVue/Common.Filter</c>.</summary>
        public const string Filter = Prefix + "Common.Filter";

        /// <summary>Catalog key <c>LogVue/Common.Apply</c>.</summary>
        public const string Apply = Prefix + "Common.Apply";

        /// <summary>Catalog key <c>LogVue/Common.Refresh</c>.</summary>
        public const string Refresh = Prefix + "Common.Refresh";

        /// <summary>Catalog key <c>LogVue/Common.Clear</c>.</summary>
        public const string Clear = Prefix + "Common.Clear";

        /// <summary>Catalog key <c>LogVue/Common.Loading</c>.</summary>
        public const string Loading = Prefix + "Common.Loading";

        /// <summary>Catalog key <c>LogVue/Common.TryAgain</c>.</summary>
        public const string TryAgain = Prefix + "Common.TryAgain";

        /// <summary>Catalog key <c>LogVue/Common.Provider</c>.</summary>
        public const string Provider = Prefix + "Common.Provider";

        /// <summary>Catalog key <c>LogVue/Common.Entries</c>.</summary>
        public const string Entries = Prefix + "Common.Entries";

        /// <summary>Catalog key <c>LogVue/Common.Oldest</c>.</summary>
        public const string Oldest = Prefix + "Common.Oldest";

        /// <summary>Catalog key <c>LogVue/Common.Local</c>.</summary>
        public const string Local = Prefix + "Common.Local";

        /// <summary>Catalog key <c>LogVue/Common.Utc</c>.</summary>
        public const string Utc = Prefix + "Common.Utc";

        /// <summary>Catalog key <c>LogVue/Common.Live</c>.</summary>
        public const string Live = Prefix + "Common.Live";

        /// <summary>Catalog key <c>LogVue/Common.Following</c>.</summary>
        public const string Following = Prefix + "Common.Following";
    }

    /// <summary>The log store panel in the sidebar.</summary>
    public static class Store
    {
        /// <summary>Catalog key <c>LogVue/Store.Heading</c>.</summary>
        public const string Heading = Prefix + "Store.Heading";

        /// <summary>Catalog key <c>LogVue/Store.ReadOnly</c>.</summary>
        public const string ReadOnly = Prefix + "Store.ReadOnly";

        /// <summary>Catalog key <c>LogVue/Store.MinimumLevel</c>.</summary>
        public const string MinimumLevel = Prefix + "Store.MinimumLevel";

        /// <summary>Catalog key <c>LogVue/Store.StoringLevel</c>.</summary>
        public const string StoringLevel = Prefix + "Store.StoringLevel";

        /// <summary>Catalog key <c>LogVue/Store.NowStoring</c>.</summary>
        public const string NowStoring = Prefix + "Store.NowStoring";

        /// <summary>Catalog key <c>LogVue/Store.RetentionDays</c>.</summary>
        public const string RetentionDays = Prefix + "Store.RetentionDays";

        /// <summary>Catalog key <c>LogVue/Store.Retention</c>.</summary>
        public const string Retention = Prefix + "Store.Retention";

        /// <summary>Catalog key <c>LogVue/Store.DeleteEntries</c>.</summary>
        public const string DeleteEntries = Prefix + "Store.DeleteEntries";

        /// <summary>Catalog key <c>LogVue/Store.SearchLogs</c>.</summary>
        public const string SearchLogs = Prefix + "Store.SearchLogs";
    }

    /// <summary>The log list.</summary>
    public static class Logs
    {
        /// <summary>Catalog key <c>LogVue/Logs.Levels</c>.</summary>
        public const string Levels = Prefix + "Logs.Levels";

        /// <summary>Catalog key <c>LogVue/Logs.ShowAll</c>.</summary>
        public const string ShowAll = Prefix + "Logs.ShowAll";

        /// <summary>Catalog key <c>LogVue/Logs.SavedQueries</c>.</summary>
        public const string SavedQueries = Prefix + "Logs.SavedQueries";

        /// <summary>Catalog key <c>LogVue/Logs.SavedQueriesEmpty</c>.</summary>
        public const string SavedQueriesEmpty = Prefix + "Logs.SavedQueriesEmpty";

        /// <summary>Catalog key <c>LogVue/Logs.DeleteSavedQuery</c>.</summary>
        public const string DeleteSavedQuery = Prefix + "Logs.DeleteSavedQuery";

        /// <summary>Catalog key <c>LogVue/Logs.SearchPlaceholder</c>.</summary>
        public const string SearchPlaceholder = Prefix + "Logs.SearchPlaceholder";

        /// <summary>Catalog key <c>LogVue/Logs.SearchLabel</c>.</summary>
        public const string SearchLabel = Prefix + "Logs.SearchLabel";

        /// <summary>Catalog key <c>LogVue/Logs.SaveThisQuery</c>.</summary>
        public const string SaveThisQuery = Prefix + "Logs.SaveThisQuery";

        /// <summary>Catalog key <c>LogVue/Logs.QuerySyntax</c>.</summary>
        public const string QuerySyntax = Prefix + "Logs.QuerySyntax";

        /// <summary>Catalog key <c>LogVue/Logs.PressSlash</c>.</summary>
        public const string PressSlash = Prefix + "Logs.PressSlash";

        /// <summary>Catalog key <c>LogVue/Logs.StopFollowing</c>.</summary>
        public const string StopFollowing = Prefix + "Logs.StopFollowing";

        /// <summary>Catalog key <c>LogVue/Logs.FollowEvery</c>.</summary>
        public const string FollowEvery = Prefix + "Logs.FollowEvery";

        /// <summary>Catalog key <c>LogVue/Logs.ShowingTimes</c>.</summary>
        public const string ShowingTimes = Prefix + "Logs.ShowingTimes";

        /// <summary>Catalog key <c>LogVue/Logs.ClearFilters</c>.</summary>
        public const string ClearFilters = Prefix + "Logs.ClearFilters";

        /// <summary>Catalog key <c>LogVue/Logs.ListLabel</c>.</summary>
        public const string ListLabel = Prefix + "Logs.ListLabel";

        /// <summary>Catalog key <c>LogVue/Logs.Time</c>.</summary>
        public const string Time = Prefix + "Logs.Time";

        /// <summary>Catalog key <c>LogVue/Logs.Level</c>.</summary>
        public const string Level = Prefix + "Logs.Level";

        /// <summary>Catalog key <c>LogVue/Logs.Message</c>.</summary>
        public const string Message = Prefix + "Logs.Message";

        /// <summary>Catalog key <c>LogVue/Logs.NewEntry</c>.</summary>
        public const string NewEntry = Prefix + "Logs.NewEntry";

        /// <summary>Catalog key <c>LogVue/Logs.NewEntries</c>.</summary>
        public const string NewEntries = Prefix + "Logs.NewEntries";

        /// <summary>Catalog key <c>LogVue/Logs.CouldNotRead</c>.</summary>
        public const string CouldNotRead = Prefix + "Logs.CouldNotRead";

        /// <summary>Catalog key <c>LogVue/Logs.QueryNotUnderstood</c>.</summary>
        public const string QueryNotUnderstood = Prefix + "Logs.QueryNotUnderstood";

        /// <summary>Catalog key <c>LogVue/Logs.NothingMatches</c>.</summary>
        public const string NothingMatches = Prefix + "Logs.NothingMatches";

        /// <summary>Catalog key <c>LogVue/Logs.NothingMatchesBody</c>.</summary>
        public const string NothingMatchesBody = Prefix + "Logs.NothingMatchesBody";

        /// <summary>Catalog key <c>LogVue/Logs.NoEntries</c>.</summary>
        public const string NoEntries = Prefix + "Logs.NoEntries";

        /// <summary>Catalog key <c>LogVue/Logs.NoEntriesBody</c>.</summary>
        public const string NoEntriesBody = Prefix + "Logs.NoEntriesBody";

        /// <summary>Catalog key <c>LogVue/Logs.LoadingOlder</c>.</summary>
        public const string LoadingOlder = Prefix + "Logs.LoadingOlder";

        /// <summary>Catalog key <c>LogVue/Logs.LoadOlder</c>.</summary>
        public const string LoadOlder = Prefix + "Logs.LoadOlder";

        /// <summary>Catalog key <c>LogVue/Logs.ThatsEverything</c>.</summary>
        public const string ThatsEverything = Prefix + "Logs.ThatsEverything";

        /// <summary>Catalog key <c>LogVue/Logs.ThatsEverythingMatching</c>.</summary>
        public const string ThatsEverythingMatching = Prefix + "Logs.ThatsEverythingMatching";

        /// <summary>Catalog key <c>LogVue/Logs.Entry</c>.</summary>
        public const string Entry = Prefix + "Logs.Entry";

        /// <summary>Catalog key <c>LogVue/Logs.EntriesWord</c>.</summary>
        public const string EntriesWord = Prefix + "Logs.EntriesWord";

        /// <summary>Catalog key <c>LogVue/Logs.Loaded</c>.</summary>
        public const string Loaded = Prefix + "Logs.Loaded";

        /// <summary>Catalog key <c>LogVue/Logs.HasException</c>.</summary>
        public const string HasException = Prefix + "Logs.HasException";
    }

    /// <summary>The entry details panel.</summary>
    public static class Details
    {
        /// <summary>Catalog key <c>LogVue/Details.Label</c>.</summary>
        public const string Label = Prefix + "Details.Label";

        /// <summary>Catalog key <c>LogVue/Details.CopyJson</c>.</summary>
        public const string CopyJson = Prefix + "Details.CopyJson";

        /// <summary>Catalog key <c>LogVue/Details.DeleteEntry</c>.</summary>
        public const string DeleteEntry = Prefix + "Details.DeleteEntry";

        /// <summary>Catalog key <c>LogVue/Details.Close</c>.</summary>
        public const string Close = Prefix + "Details.Close";

        /// <summary>Catalog key <c>LogVue/Details.Exception</c>.</summary>
        public const string Exception = Prefix + "Details.Exception";

        /// <summary>Catalog key <c>LogVue/Details.Properties</c>.</summary>
        public const string Properties = Prefix + "Details.Properties";

        /// <summary>Catalog key <c>LogVue/Details.NoProperties</c>.</summary>
        public const string NoProperties = Prefix + "Details.NoProperties";

        /// <summary>Catalog key <c>LogVue/Details.OnlyWhere</c>.</summary>
        public const string OnlyWhere = Prefix + "Details.OnlyWhere";

        /// <summary>Catalog key <c>LogVue/Details.ExcludeWhere</c>.</summary>
        public const string ExcludeWhere = Prefix + "Details.ExcludeWhere";

        /// <summary>Catalog key <c>LogVue/Details.Template</c>.</summary>
        public const string Template = Prefix + "Details.Template";

        /// <summary>Catalog key <c>LogVue/Details.OnlyTemplate</c>.</summary>
        public const string OnlyTemplate = Prefix + "Details.OnlyTemplate";

        /// <summary>Catalog key <c>LogVue/Details.ExceptionCopied</c>.</summary>
        public const string ExceptionCopied = Prefix + "Details.ExceptionCopied";

        /// <summary>Catalog key <c>LogVue/Details.EntryCopied</c>.</summary>
        public const string EntryCopied = Prefix + "Details.EntryCopied";

        /// <summary>Catalog key <c>LogVue/Details.CopyFailed</c>.</summary>
        public const string CopyFailed = Prefix + "Details.CopyFailed";
    }

    /// <summary>The delete dialog.</summary>
    public static class Cleanup
    {
        /// <summary>Catalog key <c>LogVue/Cleanup.Title</c>.</summary>
        public const string Title = Prefix + "Cleanup.Title";

        /// <summary>Catalog key <c>LogVue/Cleanup.Permanent</c>.</summary>
        public const string Permanent = Prefix + "Cleanup.Permanent";

        /// <summary>Catalog key <c>LogVue/Cleanup.Matching</c>.</summary>
        public const string Matching = Prefix + "Cleanup.Matching";

        /// <summary>Catalog key <c>LogVue/Cleanup.MatchingNeedsFilter</c>.</summary>
        public const string MatchingNeedsFilter = Prefix + "Cleanup.MatchingNeedsFilter";

        /// <summary>Catalog key <c>LogVue/Cleanup.OlderThan</c>.</summary>
        public const string OlderThan = Prefix + "Cleanup.OlderThan";

        /// <summary>Catalog key <c>LogVue/Cleanup.Days</c>.</summary>
        public const string Days = Prefix + "Cleanup.Days";

        /// <summary>Catalog key <c>LogVue/Cleanup.Before</c>.</summary>
        public const string Before = Prefix + "Cleanup.Before";

        /// <summary>Catalog key <c>LogVue/Cleanup.Everything</c>.</summary>
        public const string Everything = Prefix + "Cleanup.Everything";

        /// <summary>Catalog key <c>LogVue/Cleanup.Empties</c>.</summary>
        public const string Empties = Prefix + "Cleanup.Empties";

        /// <summary>Catalog key <c>LogVue/Cleanup.Deleting</c>.</summary>
        public const string Deleting = Prefix + "Cleanup.Deleting";

        /// <summary>Catalog key <c>LogVue/Cleanup.Counting</c>.</summary>
        public const string Counting = Prefix + "Cleanup.Counting";

        /// <summary>Catalog key <c>LogVue/Cleanup.WillDeleteOne</c>.</summary>
        public const string WillDeleteOne = Prefix + "Cleanup.WillDeleteOne";

        /// <summary>Catalog key <c>LogVue/Cleanup.WillDeleteMany</c>.</summary>
        public const string WillDeleteMany = Prefix + "Cleanup.WillDeleteMany";
    }

    /// <summary>Confirmations and toasts.</summary>
    public static class Confirm
    {
        /// <summary>Catalog key <c>LogVue/Confirm.DeleteEntry</c>.</summary>
        public const string DeleteEntry = Prefix + "Confirm.DeleteEntry";

        /// <summary>Catalog key <c>LogVue/Confirm.DeleteEntryBody</c>.</summary>
        public const string DeleteEntryBody = Prefix + "Confirm.DeleteEntryBody";

        /// <summary>Catalog key <c>LogVue/Confirm.DeleteQuery</c>.</summary>
        public const string DeleteQuery = Prefix + "Confirm.DeleteQuery";

        /// <summary>Catalog key <c>LogVue/Confirm.DeleteQueryBody</c>.</summary>
        public const string DeleteQueryBody = Prefix + "Confirm.DeleteQueryBody";

        /// <summary>Catalog key <c>LogVue/Confirm.DeletedOne</c>.</summary>
        public const string DeletedOne = Prefix + "Confirm.DeletedOne";

        /// <summary>Catalog key <c>LogVue/Confirm.DeletedMany</c>.</summary>
        public const string DeletedMany = Prefix + "Confirm.DeletedMany";

        /// <summary>Catalog key <c>LogVue/Confirm.Saved</c>.</summary>
        public const string Saved = Prefix + "Confirm.Saved";

        /// <summary>Catalog key <c>LogVue/Confirm.SaveQuery</c>.</summary>
        public const string SaveQuery = Prefix + "Confirm.SaveQuery";

        /// <summary>Catalog key <c>LogVue/Confirm.Name</c>.</summary>
        public const string Name = Prefix + "Confirm.Name";
    }

    /// <summary>The time range picker.</summary>
    public static class Range
    {
        /// <summary>Catalog key <c>LogVue/Range.Last15Minutes</c>.</summary>
        public const string Last15Minutes = Prefix + "Range.Last15Minutes";

        /// <summary>Catalog key <c>LogVue/Range.LastHour</c>.</summary>
        public const string LastHour = Prefix + "Range.LastHour";

        /// <summary>Catalog key <c>LogVue/Range.Last6Hours</c>.</summary>
        public const string Last6Hours = Prefix + "Range.Last6Hours";

        /// <summary>Catalog key <c>LogVue/Range.Last24Hours</c>.</summary>
        public const string Last24Hours = Prefix + "Range.Last24Hours";

        /// <summary>Catalog key <c>LogVue/Range.Last7Days</c>.</summary>
        public const string Last7Days = Prefix + "Range.Last7Days";

        /// <summary>Catalog key <c>LogVue/Range.Last30Days</c>.</summary>
        public const string Last30Days = Prefix + "Range.Last30Days";

        /// <summary>Catalog key <c>LogVue/Range.All</c>.</summary>
        public const string All = Prefix + "Range.All";

        /// <summary>Catalog key <c>LogVue/Range.Custom</c>.</summary>
        public const string Custom = Prefix + "Range.Custom";

        /// <summary>Catalog key <c>LogVue/Range.From</c>.</summary>
        public const string From = Prefix + "Range.From";

        /// <summary>Catalog key <c>LogVue/Range.To</c>.</summary>
        public const string To = Prefix + "Range.To";

        /// <summary>Catalog key <c>LogVue/Range.Since</c>.</summary>
        public const string Since = Prefix + "Range.Since";

        /// <summary>Catalog key <c>LogVue/Range.Before</c>.</summary>
        public const string Before = Prefix + "Range.Before";

        /// <summary>Catalog key <c>LogVue/Range.WithExceptions</c>.</summary>
        public const string WithExceptions = Prefix + "Range.WithExceptions";

        /// <summary>Catalog key <c>LogVue/Range.CustomTime</c>.</summary>
        public const string CustomTime = Prefix + "Range.CustomTime";

        /// <summary>Catalog key <c>LogVue/Range.ShowLevel</c>.</summary>
        public const string ShowLevel = Prefix + "Range.ShowLevel";

        /// <summary>Catalog key <c>LogVue/Range.StopLevel</c>.</summary>
        public const string StopLevel = Prefix + "Range.StopLevel";

        /// <summary>Catalog key <c>LogVue/Range.ExceptionsOnly</c>.</summary>
        public const string ExceptionsOnly = Prefix + "Range.ExceptionsOnly";

        /// <summary>Catalog key <c>LogVue/Range.Levels</c>.</summary>
        public const string Levels = Prefix + "Range.Levels";
    }

    /// <summary>Query syntax help.</summary>
    public static class Help
    {
        /// <summary>Catalog key <c>LogVue/Help.Search</c>.</summary>
        public const string Search = Prefix + "Help.Search";

        /// <summary>Catalog key <c>LogVue/Help.SearchBody</c>.</summary>
        public const string SearchBody = Prefix + "Help.SearchBody";

        /// <summary>Catalog key <c>LogVue/Help.Filter</c>.</summary>
        public const string Filter = Prefix + "Help.Filter";

        /// <summary>Catalog key <c>LogVue/Help.FilterBody</c>.</summary>
        public const string FilterBody = Prefix + "Help.FilterBody";

        /// <summary>Catalog key <c>LogVue/Help.Examples</c>.</summary>
        public const string Examples = Prefix + "Help.Examples";
    }

    /// <summary>The overview page.</summary>
    public static class Dash
    {
        /// <summary>Catalog key <c>LogVue/Dash.Intro</c>.</summary>
        public const string Intro = Prefix + "Dash.Intro";

        /// <summary>Catalog key <c>LogVue/Dash.Overview</c>.</summary>
        public const string Overview = Prefix + "Dash.Overview";

        /// <summary>Catalog key <c>LogVue/Dash.Event</c>.</summary>
        public const string Event = Prefix + "Dash.Event";

        /// <summary>Catalog key <c>LogVue/Dash.Events</c>.</summary>
        public const string Events = Prefix + "Dash.Events";

        /// <summary>Catalog key <c>LogVue/Dash.NoEvents</c>.</summary>
        public const string NoEvents = Prefix + "Dash.NoEvents";

        /// <summary>Catalog key <c>LogVue/Dash.NoEventsBody</c>.</summary>
        public const string NoEventsBody = Prefix + "Dash.NoEventsBody";

        /// <summary>Catalog key <c>LogVue/Dash.SearchAll</c>.</summary>
        public const string SearchAll = Prefix + "Dash.SearchAll";

        /// <summary>Catalog key <c>LogVue/Dash.Exceptions</c>.</summary>
        public const string Exceptions = Prefix + "Dash.Exceptions";

        /// <summary>Catalog key <c>LogVue/Dash.Total</c>.</summary>
        public const string Total = Prefix + "Dash.Total";

        /// <summary>Catalog key <c>LogVue/Dash.Volume</c>.</summary>
        public const string Volume = Prefix + "Dash.Volume";

        /// <summary>Catalog key <c>LogVue/Dash.ByLevel</c>.</summary>
        public const string ByLevel = Prefix + "Dash.ByLevel";

        /// <summary>Catalog key <c>LogVue/Dash.TopSources</c>.</summary>
        public const string TopSources = Prefix + "Dash.TopSources";

        /// <summary>Catalog key <c>LogVue/Dash.NoSource</c>.</summary>
        public const string NoSource = Prefix + "Dash.NoSource";

        /// <summary>Catalog key <c>LogVue/Dash.Repeating</c>.</summary>
        public const string Repeating = Prefix + "Dash.Repeating";

        /// <summary>Catalog key <c>LogVue/Dash.NothingToGroup</c>.</summary>
        public const string NothingToGroup = Prefix + "Dash.NothingToGroup";

        /// <summary>Catalog key <c>LogVue/Dash.EachMinute</c>.</summary>
        public const string EachMinute = Prefix + "Dash.EachMinute";

        /// <summary>Catalog key <c>LogVue/Dash.EveryMinutes</c>.</summary>
        public const string EveryMinutes = Prefix + "Dash.EveryMinutes";

        /// <summary>Catalog key <c>LogVue/Dash.EachHour</c>.</summary>
        public const string EachHour = Prefix + "Dash.EachHour";

        /// <summary>Catalog key <c>LogVue/Dash.EveryHours</c>.</summary>
        public const string EveryHours = Prefix + "Dash.EveryHours";

        /// <summary>Catalog key <c>LogVue/Dash.EachDay</c>.</summary>
        public const string EachDay = Prefix + "Dash.EachDay";

        /// <summary>Catalog key <c>LogVue/Dash.EachWeek</c>.</summary>
        public const string EachWeek = Prefix + "Dash.EachWeek";

        /// <summary>Catalog key <c>LogVue/Dash.EachMonth</c>.</summary>
        public const string EachMonth = Prefix + "Dash.EachMonth";

        /// <summary>Catalog key <c>LogVue/Dash.PerDay</c>.</summary>
        public const string PerDay = Prefix + "Dash.PerDay";

        /// <summary>Catalog key <c>LogVue/Dash.PerHour</c>.</summary>
        public const string PerHour = Prefix + "Dash.PerHour";

        /// <summary>Catalog key <c>LogVue/Dash.PerMinute</c>.</summary>
        public const string PerMinute = Prefix + "Dash.PerMinute";

        /// <summary>Catalog key <c>LogVue/Dash.NoChange</c>.</summary>
        public const string NoChange = Prefix + "Dash.NoChange";

        /// <summary>Catalog key <c>LogVue/Dash.NonePrevious</c>.</summary>
        public const string NonePrevious = Prefix + "Dash.NonePrevious";

        /// <summary>Catalog key <c>LogVue/Dash.VsPrevious</c>.</summary>
        public const string VsPrevious = Prefix + "Dash.VsPrevious";

        /// <summary>Catalog key <c>LogVue/Dash.ChartEvents</c>.</summary>
        public const string ChartEvents = Prefix + "Dash.ChartEvents";
    }

    /// <summary>Relative times.</summary>
    public static class Time
    {
        /// <summary>Catalog key <c>LogVue/Time.JustNow</c>.</summary>
        public const string JustNow = Prefix + "Time.JustNow";

        /// <summary>Catalog key <c>LogVue/Time.SecondsAgo</c>.</summary>
        public const string SecondsAgo = Prefix + "Time.SecondsAgo";

        /// <summary>Catalog key <c>LogVue/Time.MinutesAgo</c>.</summary>
        public const string MinutesAgo = Prefix + "Time.MinutesAgo";

        /// <summary>Catalog key <c>LogVue/Time.HoursAgo</c>.</summary>
        public const string HoursAgo = Prefix + "Time.HoursAgo";

        /// <summary>Catalog key <c>LogVue/Time.DaysAgo</c>.</summary>
        public const string DaysAgo = Prefix + "Time.DaysAgo";
    }

    /// <summary>Messages returned to the dashboard from the services and the query language.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>LogVue/Errors.QueryName</c>.</summary>
        public const string QueryName = Prefix + "Errors.QueryName";

        /// <summary>Catalog key <c>LogVue/Errors.QueryNameLength</c>.</summary>
        public const string QueryNameLength = Prefix + "Errors.QueryNameLength";

        /// <summary>Catalog key <c>LogVue/Errors.QueryEmpty</c>.</summary>
        public const string QueryEmpty = Prefix + "Errors.QueryEmpty";

        /// <summary>Catalog key <c>LogVue/Errors.QueryLength</c>.</summary>
        public const string QueryLength = Prefix + "Errors.QueryLength";

        /// <summary>Catalog key <c>LogVue/Errors.QueryNotFound</c>.</summary>
        public const string QueryNotFound = Prefix + "Errors.QueryNotFound";

        /// <summary>Catalog key <c>LogVue/Errors.NotALevel</c>.</summary>
        public const string NotALevel = Prefix + "Errors.NotALevel";

        /// <summary>Catalog key <c>LogVue/Errors.CouldNot</c>.</summary>
        public const string CouldNot = Prefix + "Errors.CouldNot";

        /// <summary>Catalog key <c>LogVue/Errors.SearchLog</c>.</summary>
        public const string SearchLog = Prefix + "Errors.SearchLog";

        /// <summary>Catalog key <c>LogVue/Errors.CountByLevel</c>.</summary>
        public const string CountByLevel = Prefix + "Errors.CountByLevel";

        /// <summary>Catalog key <c>LogVue/Errors.SummariseStore</c>.</summary>
        public const string SummariseStore = Prefix + "Errors.SummariseStore";

        /// <summary>Catalog key <c>LogVue/Errors.SummariseActivity</c>.</summary>
        public const string SummariseActivity = Prefix + "Errors.SummariseActivity";

        /// <summary>Catalog key <c>LogVue/Errors.CountMatching</c>.</summary>
        public const string CountMatching = Prefix + "Errors.CountMatching";

        /// <summary>Catalog key <c>LogVue/Errors.DeleteEntry</c>.</summary>
        public const string DeleteEntry = Prefix + "Errors.DeleteEntry";

        /// <summary>Catalog key <c>LogVue/Errors.DeleteMatching</c>.</summary>
        public const string DeleteMatching = Prefix + "Errors.DeleteMatching";

        /// <summary>Catalog key <c>LogVue/Errors.DeleteOld</c>.</summary>
        public const string DeleteOld = Prefix + "Errors.DeleteOld";

        /// <summary>Catalog key <c>LogVue/Errors.QueryEmptyExpression</c>.</summary>
        public const string QueryEmptyExpression = Prefix + "Errors.QueryEmptyExpression";

        /// <summary>Catalog key <c>LogVue/Errors.QuotedEmpty</c>.</summary>
        public const string QuotedEmpty = Prefix + "Errors.QuotedEmpty";

        /// <summary>Catalog key <c>LogVue/Errors.ExpectedAndOr</c>.</summary>
        public const string ExpectedAndOr = Prefix + "Errors.ExpectedAndOr";

        /// <summary>Catalog key <c>LogVue/Errors.ExpectedClose</c>.</summary>
        public const string ExpectedClose = Prefix + "Errors.ExpectedClose";

        /// <summary>Catalog key <c>LogVue/Errors.ExpectedName</c>.</summary>
        public const string ExpectedName = Prefix + "Errors.ExpectedName";

        /// <summary>Catalog key <c>LogVue/Errors.ExpectedOperator</c>.</summary>
        public const string ExpectedOperator = Prefix + "Errors.ExpectedOperator";

        /// <summary>Catalog key <c>LogVue/Errors.ExpectedValue</c>.</summary>
        public const string ExpectedValue = Prefix + "Errors.ExpectedValue";

        /// <summary>Catalog key <c>LogVue/Errors.LikeNeedsQuotes</c>.</summary>
        public const string LikeNeedsQuotes = Prefix + "Errors.LikeNeedsQuotes";

        /// <summary>Catalog key <c>LogVue/Errors.AtEnd</c>.</summary>
        public const string AtEnd = Prefix + "Errors.AtEnd";

        /// <summary>Catalog key <c>LogVue/Errors.AtPosition</c>.</summary>
        public const string AtPosition = Prefix + "Errors.AtPosition";

        /// <summary>Catalog key <c>LogVue/Errors.UnexpectedChar</c>.</summary>
        public const string UnexpectedChar = Prefix + "Errors.UnexpectedChar";

        /// <summary>Catalog key <c>LogVue/Errors.Unterminated</c>.</summary>
        public const string Unterminated = Prefix + "Errors.Unterminated";

        /// <summary>Catalog key <c>LogVue/Errors.NotLikeOnly</c>.</summary>
        public const string NotLikeOnly = Prefix + "Errors.NotLikeOnly";

        /// <summary>Catalog key <c>LogVue/Errors.Timestamp</c>.</summary>
        public const string Timestamp = Prefix + "Errors.Timestamp";

        /// <summary>Catalog key <c>LogVue/Errors.LevelOperator</c>.</summary>
        public const string LevelOperator = Prefix + "Errors.LevelOperator";

        /// <summary>Catalog key <c>LogVue/Errors.UnknownLevel</c>.</summary>
        public const string UnknownLevel = Prefix + "Errors.UnknownLevel";
    }
}
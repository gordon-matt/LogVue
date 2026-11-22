namespace LogVue;

/// <summary>Table names, column lengths, and provider keys shared by every database package.</summary>
public static class Constants
{
    /// <summary>
    /// LogVue usually shares a database with the host application, so it keeps its own migration
    /// history. Using EF's default table would make each side think the other's migrations are
    /// missing.
    /// </summary>
    public const string MigrationsHistoryTable = "__LogVueMigrationsHistory";

    /// <summary>Database schema for providers that support one (SQL Server and PostgreSQL).</summary>
    public const string Schema = "logvue";

    /// <summary>
    /// Prepended to every table name on providers without schemas. In MySQL a schema is a database,
    /// and SQLite has none, so the tables stay unqualified and are prefixed instead.
    /// </summary>
    public const string TablePrefix = "LogVue_";

    /// <summary>
    /// Unqualified table names. The schema or <see cref="TablePrefix"/> is applied by the context.
    /// </summary>
    public static class Tables
    {
        /// <summary>The event table. The value is <c>Entries</c>.</summary>
        public const string Entries = "Entries";

        /// <summary>The property table. The value is <c>EntryProperties</c>.</summary>
        public const string EntryProperties = "EntryProperties";

        /// <summary>The saved-query table. The value is <c>SavedQueries</c>.</summary>
        public const string SavedQueries = "SavedQueries";
    }

    /// <summary>Column lengths used by the entity maps.</summary>
    public static class MaxLengths
    {
        /// <summary>Kept short enough to sit in a composite index on every provider.</summary>
        public const int PropertyName = 256;

        /// <summary>The longest saved-query name. The value is 128.</summary>
        public const int SavedQueryName = 128;

        /// <summary>The longest saved-query text. The value is 4000.</summary>
        public const int SavedQueryText = 4000;
    }

    /// <summary>The values <see cref="Data.ILogVueDbContextFactory.ProviderName"/> returns.</summary>
    public static class DatabaseProviders
    {
        /// <summary>The MySQL provider name. The value is <c>MySql</c>.</summary>
        public const string MySql = "MySql";

        /// <summary>The PostgreSQL provider name. The value is <c>Npgsql</c>.</summary>
        public const string Npgsql = "Npgsql";

        /// <summary>The SQLite provider name. The value is <c>Sqlite</c>.</summary>
        public const string Sqlite = "Sqlite";

        /// <summary>The SQL Server provider name. The value is <c>SqlServer</c>.</summary>
        public const string SqlServer = "SqlServer";
    }
}
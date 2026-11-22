namespace LogVue.Data.Entities;

/// <summary>
/// One stored event. The identity key doubles as the paging cursor: it only ever grows, so
/// "older than id N" is an index seek where Sejil's OFFSET paging re-read every skipped row.
/// </summary>
public class LogEntry : BaseEntity<long>
{
    /// <summary>Always UTC.</summary>
    public DateTime Timestamp { get; set; }

    /// <summary>Stored as an integer, so level filters compare numbers rather than strings.</summary>
    public LogVueLevel Level { get; set; }

    /// <summary>The message with its template rendered, as it would read in a text log.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>The original template. Empty when the logger had none.</summary>
    public string MessageTemplate { get; set; } = string.Empty;

    /// <summary>The exception text, or <see langword="null"/> when there was none.</summary>
    public string? Exception { get; set; }

    /// <summary>The structured properties. They are deleted with the entry.</summary>
    public ICollection<LogEntryProperty> Properties { get; set; } = [];
}

/// <summary>Maps an event to <see cref="Constants.Tables.Entries"/>, with indexes for time and for level plus id.</summary>
public class LogEntryMap : IEntityTypeConfiguration<LogEntry>
{
    /// <summary>Maps the timestamp as UTC, the level as an integer, and cascades a delete to the properties.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<LogEntry> builder)
    {
        builder.ToTable(Constants.Tables.Entries);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).ValueGeneratedOnAdd();
        builder.Property(m => m.Timestamp).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.Level).HasConversion<int>();
        builder.Property(m => m.Message).IsRequired().IsUnicode(true);
        builder.Property(m => m.MessageTemplate).IsRequired().IsUnicode(true);
        builder.Property(m => m.Exception).IsUnicode(true);

        builder.HasMany(m => m.Properties)
            .WithOne(m => m.LogEntry)
            .HasForeignKey(m => m.LogEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => m.Timestamp);

        // Level leads so "errors, newest first" is a seek followed by an ordered range read.
        builder.HasIndex(m => new { m.Level, m.Id });
    }
}
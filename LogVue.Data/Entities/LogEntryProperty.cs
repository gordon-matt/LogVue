namespace LogVue.Data.Entities;

/// <summary>One structured property of a stored event, rendered as text.</summary>
public class LogEntryProperty : BaseEntity<long>
{
    /// <summary>The entry this property belongs to.</summary>
    public long LogEntryId { get; set; }

    /// <summary>The entry this property belongs to.</summary>
    public LogEntry LogEntry { get; set; } = null!;

    /// <summary>The property name. Together with the entry id it is indexed, and it is at most 256 characters.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The property rendered as text. Scalars are stored without surrounding quotes so a
    /// query for <c>SourceContext = 'MyApp.Worker'</c> matches what the user sees.
    /// </summary>
    public string? Value { get; set; }
}

/// <summary>Maps a property to <see cref="Constants.Tables.EntryProperties"/> with an index on the entry and the name.</summary>
public class LogEntryPropertyMap : IEntityTypeConfiguration<LogEntryProperty>
{
    /// <summary>Maps the name with its maximum length and indexes it beside the entry id.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<LogEntryProperty> builder)
    {
        builder.ToTable(Constants.Tables.EntryProperties);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).ValueGeneratedOnAdd();
        builder.Property(m => m.Name).IsRequired().HasMaxLength(Constants.MaxLengths.PropertyName).IsUnicode(true);
        builder.Property(m => m.Value).IsUnicode(true);

        // Property filters compile to a correlated EXISTS, which this index answers with one seek
        // per candidate entry. Sejil grouped the entire property table on every such query.
        builder.HasIndex(m => new { m.LogEntryId, m.Name });
    }
}
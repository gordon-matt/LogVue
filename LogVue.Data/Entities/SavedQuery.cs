namespace LogVue.Data.Entities;

/// <summary>A named query. The name is unique.</summary>
public class SavedQuery : BaseEntity<int>
{
    /// <summary>The name shown in the list. At most 128 characters.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The query text. At most 4000 characters.</summary>
    public string Query { get; set; } = string.Empty;

    /// <summary>When the query was first saved, stored and read as UTC.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Maps a saved query to <see cref="Constants.Tables.SavedQueries"/> with a unique name.</summary>
public class SavedQueryMap : IEntityTypeConfiguration<SavedQuery>
{
    /// <summary>Maps the name as unique, limits the text, and stores the created time as UTC.</summary>
    /// <param name="builder">The entity builder.</param>
    public void Configure(EntityTypeBuilder<SavedQuery> builder)
    {
        builder.ToTable(Constants.Tables.SavedQueries);
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name).IsRequired().HasMaxLength(Constants.MaxLengths.SavedQueryName).IsUnicode(true);
        builder.Property(m => m.Query).IsRequired().HasMaxLength(Constants.MaxLengths.SavedQueryText).IsUnicode(true);
        builder.Property(m => m.CreatedAt).HasConversion(UtcDateTimeConverter.Instance);

        builder.HasIndex(m => m.Name).IsUnique();
    }
}
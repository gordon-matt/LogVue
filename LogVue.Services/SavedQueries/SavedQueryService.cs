namespace LogVue.Services.SavedQueries;

/// <summary>Stores named queries in the registered database.</summary>
public sealed class SavedQueryService(
    IOptions<LogVueOptions> options,
    ILogVueQueryDialect dialect,
    IRepository<SavedQuery> repository,
    IStringLocalizer localizer) : ISavedQueryService
{
    /// <inheritdoc/>
    public async Task<Result<IReadOnlyList<SavedQueryDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var queries = await repository.FindAsync(new SearchOptions<SavedQuery>
        {
            OrderBy = q => q.OrderBy(x => x.Name),
            CancellationToken = cancellationToken,
        });

        return Result<IReadOnlyList<SavedQueryDto>>.Success([.. queries.Select(ToDto)]);
    }

    /// <inheritdoc/>
    public async Task<Result<SavedQueryDto>> SaveAsync(SaveQueryRequest request, CancellationToken cancellationToken = default)
    {
        if (options.Value.ReadOnly)
        {
            return Result<SavedQueryDto>.Forbidden();
        }

        string name = request.Name.Trim();
        string query = request.Query.Trim();

        if (name.Length == 0)
        {
            return Result<SavedQueryDto>.Invalid(new ValidationError(nameof(request.Name), localizer[LogVueStrings.Errors.QueryName]));
        }

        if (name.Length > Constants.MaxLengths.SavedQueryName)
        {
            return Result<SavedQueryDto>.Invalid(new ValidationError(
                nameof(request.Name), localizer[LogVueStrings.Errors.QueryNameLength, Constants.MaxLengths.SavedQueryName]));
        }

        if (query.Length == 0)
        {
            return Result<SavedQueryDto>.Invalid(new ValidationError(nameof(request.Query), localizer[LogVueStrings.Errors.QueryEmpty]));
        }

        if (query.Length > Constants.MaxLengths.SavedQueryText)
        {
            return Result<SavedQueryDto>.Invalid(new ValidationError(
                nameof(request.Query), localizer[LogVueStrings.Errors.QueryLength, Constants.MaxLengths.SavedQueryText]));
        }

        try
        {
            new LogQueryCompiler(dialect, localizer).Compile(query);
        }
        catch (LogQueryException ex)
        {
            return Result<SavedQueryDto>.Invalid(new ValidationError(nameof(request.Query), ex.Message));
        }

        var existing = await repository.FindOneAsync(new SearchOptions<SavedQuery>
        {
            Query = x => x.Name == name,
            CancellationToken = cancellationToken,
        });

        if (existing is not null)
        {
            existing.Query = query;
            await repository.UpdateAsync(existing, ContextOptions.ForCancellationToken(cancellationToken));
            return Result<SavedQueryDto>.Success(ToDto(existing));
        }

        var saved = await repository.InsertAsync(
            new SavedQuery { Name = name, Query = query, CreatedAt = DateTime.UtcNow },
            ContextOptions.ForCancellationToken(cancellationToken));

        return Result<SavedQueryDto>.Success(ToDto(saved));
    }

    /// <inheritdoc/>
    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (options.Value.ReadOnly)
        {
            return Result.Forbidden();
        }

        int deleted = await repository.DeleteAsync(x => x.Id == id, ContextOptions.ForCancellationToken(cancellationToken));

        return deleted == 0
            ? Result.NotFound(localizer[LogVueStrings.Errors.QueryNotFound, id])
            : Result.Success();
    }

    private static SavedQueryDto ToDto(SavedQuery query) => new(query.Id, query.Name, query.Query, query.CreatedAt);
}
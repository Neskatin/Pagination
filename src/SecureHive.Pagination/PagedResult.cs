namespace SecureHive.Pagination;

/// <summary>
/// Represents the result of an offset-based pagination query.
/// </summary>
/// <typeparam name="TEntity">The entity type contained in the page.</typeparam>
/// <param name="Items">The items returned for the requested page.</param>
/// <param name="Page">The normalized one-based page number.</param>
/// <param name="PageSize">The normalized number of items requested per page.</param>
/// <param name="TotalCount">The total number of items that match the request before paging is applied.</param>
public sealed record PagedResult<TEntity>(IReadOnlyList<TEntity> Items, int Page, int PageSize, int TotalCount)
{
    /// <summary>
    /// Gets the total number of pages represented by <see cref="TotalCount"/> and <see cref="PageSize"/>.
    /// </summary>
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
}

/// <summary>
/// Represents the result of a keyset pagination query.
/// </summary>
/// <typeparam name="TEntity">The entity type contained in the page.</typeparam>
/// <param name="Items">The items returned for the requested cursor position.</param>
/// <param name="PageSize">The normalized number of items requested for the page.</param>
/// <param name="Next">The cursor that can be used to request the next page, or <see langword="null"/> when no cursor is available.</param>
/// <param name="Previous">The cursor that can be used to request the previous page, or <see langword="null"/> when no cursor is available.</param>
/// <param name="HasNextPage">A value indicating whether another page is available after this result.</param>
/// <param name="HasPreviousPage">A value indicating whether another page is available before this result.</param>
public sealed record KeysetPagedResult<TEntity>(
    IReadOnlyList<TEntity> Items,
    int PageSize,
    KeysetCursor? Next,
    KeysetCursor? Previous,
    bool HasNextPage,
    bool HasPreviousPage);

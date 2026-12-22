namespace SecureHive.Pagination;

/// <summary>
/// Provides helpers for normalizing pagination values.
/// </summary>
public static class PaginationPage
{
    /// <summary>
    /// Normalizes a page number to a one-based value.
    /// </summary>
    /// <param name="page">The requested page number.</param>
    /// <returns>The requested page number, or <c>1</c> when the value is less than <c>1</c>.</returns>
    public static int NormalizePage(int page) => Math.Max(page, 1);

    /// <summary>
    /// Normalizes a page size to a positive value.
    /// </summary>
    /// <param name="pageSize">The requested page size.</param>
    /// <returns>The requested page size, or <c>1</c> when the value is less than <c>1</c>.</returns>
    public static int NormalizePageSize(int pageSize) => Math.Max(pageSize, 1);
}

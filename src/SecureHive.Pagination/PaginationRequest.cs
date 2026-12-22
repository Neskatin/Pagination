namespace SecureHive.Pagination;

/// <summary>
/// Describes an offset pagination request.
/// </summary>
public sealed record PaginationRequest
{
    /// <summary>
    /// Gets the one-based page number to request.
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    /// Gets the number of items to request per page.
    /// </summary>
    public int PageSize { get; init; } = 25;

    /// <summary>
    /// Gets the filters to apply before sorting and paging.
    /// </summary>
    public IReadOnlyList<FilterDescriptor> Filters { get; init; } = [];

    /// <summary>
    /// Gets the sort fields to apply before paging.
    /// </summary>
    public IReadOnlyList<SortDescriptor> Sorts { get; init; } = [];

    /// <summary>
    /// Gets the grouping fields to validate for the request.
    /// </summary>
    public IReadOnlyList<GroupDescriptor> Groups { get; init; } = [];
}

/// <summary>
/// Describes a filter applied to a configured pagination field.
/// </summary>
public sealed record FilterDescriptor
{
    /// <summary>
    /// Gets the configured field name to filter.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Gets the filter operation to apply.
    /// </summary>
    public required PaginationFilterOperator Operator { get; init; }

    /// <summary>
    /// Gets the filter value.
    /// </summary>
    public object? Value { get; init; }
}

/// <summary>
/// Describes a sort applied to a configured pagination field.
/// </summary>
public sealed record SortDescriptor
{
    /// <summary>
    /// Gets the configured field name to sort.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Gets a value indicating whether the sort is descending.
    /// </summary>
    public bool Descending { get; init; }
}

/// <summary>
/// Describes a grouping field that should be validated for the request.
/// </summary>
public sealed record GroupDescriptor
{
    /// <summary>
    /// Gets the configured field name to group.
    /// </summary>
    public required string Field { get; init; }
}

/// <summary>
/// Describes a keyset pagination request.
/// </summary>
public sealed record KeysetPaginationRequest
{
    /// <summary>
    /// Gets the number of items to request.
    /// </summary>
    public int PageSize { get; init; } = 25;

    /// <summary>
    /// Gets the filters to apply before cursor comparison and sorting.
    /// </summary>
    public IReadOnlyList<FilterDescriptor> Filters { get; init; } = [];

    /// <summary>
    /// Gets the sort fields that define the keyset order.
    /// </summary>
    public IReadOnlyList<SortDescriptor> Sorts { get; init; } = [];

    /// <summary>
    /// Gets the grouping fields to validate for the request.
    /// </summary>
    public IReadOnlyList<GroupDescriptor> Groups { get; init; } = [];

    /// <summary>
    /// Gets the cursor after which results should be returned.
    /// </summary>
    public KeysetCursor? After { get; init; }

    /// <summary>
    /// Gets the cursor before which results should be returned.
    /// </summary>
    public KeysetCursor? Before { get; init; }
}

/// <summary>
/// Represents a keyset cursor made from configured sort field values.
/// </summary>
public sealed record KeysetCursor
{
    /// <summary>
    /// Gets the cursor values keyed by configured sort field name.
    /// </summary>
    public IReadOnlyList<KeysetCursorValue> Values { get; init; } = [];
}

/// <summary>
/// Represents a single field value in a keyset cursor.
/// </summary>
public sealed record KeysetCursorValue
{
    /// <summary>
    /// Gets the configured sort field name.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Gets the cursor value for the field.
    /// </summary>
    public object? Value { get; init; }
}

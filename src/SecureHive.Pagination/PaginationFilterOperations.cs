namespace SecureHive.Pagination;

/// <summary>
/// Defines the filter operations that can be enabled for a pagination field.
/// </summary>
[Flags]
public enum PaginationFilterOperations
{
    /// <summary>
    /// No filter operations are allowed.
    /// </summary>
    None = 0,

    /// <summary>
    /// Allows equality comparisons.
    /// </summary>
    Equals = 1 << 0,

    /// <summary>
    /// Allows inequality comparisons.
    /// </summary>
    NotEquals = 1 << 1,

    /// <summary>
    /// Allows substring comparisons.
    /// </summary>
    Contains = 1 << 2,

    /// <summary>
    /// Allows prefix comparisons.
    /// </summary>
    StartsWith = 1 << 3,

    /// <summary>
    /// Allows suffix comparisons.
    /// </summary>
    EndsWith = 1 << 4,

    /// <summary>
    /// Allows greater-than comparisons.
    /// </summary>
    GreaterThan = 1 << 5,

    /// <summary>
    /// Allows greater-than-or-equal comparisons.
    /// </summary>
    GreaterThanOrEqual = 1 << 6,

    /// <summary>
    /// Allows less-than comparisons.
    /// </summary>
    LessThan = 1 << 7,

    /// <summary>
    /// Allows less-than-or-equal comparisons.
    /// </summary>
    LessThanOrEqual = 1 << 8,

    /// <summary>
    /// Allows membership comparisons against a collection of values.
    /// </summary>
    In = 1 << 9,

    /// <summary>
    /// Allows all supported filter operations.
    /// </summary>
    All = Equals | NotEquals | Contains | StartsWith | EndsWith | GreaterThan | GreaterThanOrEqual | LessThan | LessThanOrEqual | In
}

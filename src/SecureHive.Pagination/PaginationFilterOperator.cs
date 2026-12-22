namespace SecureHive.Pagination;

/// <summary>
/// Identifies the filter operation requested for a field.
/// </summary>
public enum PaginationFilterOperator
{
    /// <summary>
    /// Matches values equal to the supplied value.
    /// </summary>
    Equals,

    /// <summary>
    /// Matches values not equal to the supplied value.
    /// </summary>
    NotEquals,

    /// <summary>
    /// Matches string values that contain the supplied value.
    /// </summary>
    Contains,

    /// <summary>
    /// Matches string values that start with the supplied value.
    /// </summary>
    StartsWith,

    /// <summary>
    /// Matches string values that end with the supplied value.
    /// </summary>
    EndsWith,

    /// <summary>
    /// Matches values greater than the supplied value.
    /// </summary>
    GreaterThan,

    /// <summary>
    /// Matches values greater than or equal to the supplied value.
    /// </summary>
    GreaterThanOrEqual,

    /// <summary>
    /// Matches values less than the supplied value.
    /// </summary>
    LessThan,

    /// <summary>
    /// Matches values less than or equal to the supplied value.
    /// </summary>
    LessThanOrEqual,

    /// <summary>
    /// Matches values contained in the supplied collection.
    /// </summary>
    In
}

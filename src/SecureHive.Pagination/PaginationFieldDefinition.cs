namespace SecureHive.Pagination;

/// <summary>
/// Describes a field configured for generated pagination code.
/// </summary>
/// <param name="InputName">The field name accepted in pagination requests.</param>
/// <param name="EntityPath">The entity member path used by generated query expressions.</param>
/// <param name="Filters">The filter operations allowed for the field.</param>
/// <param name="Sort">A value indicating whether sorting is allowed for the field.</param>
/// <param name="Group">A value indicating whether grouping validation is allowed for the field.</param>
public sealed record PaginationFieldDefinition(
    string InputName,
    string EntityPath,
    PaginationFilterOperations Filters,
    bool Sort,
    bool Group);

namespace SecureHive.Pagination;

/// <summary>
/// Configures a field that can be used by generated pagination code.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true, Inherited = false)]
public sealed class PaginationFieldAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaginationFieldAttribute"/> class using the attributed member name.
    /// </summary>
    public PaginationFieldAttribute()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaginationFieldAttribute"/> class with an input field name.
    /// </summary>
    /// <param name="inputName">The field name accepted in pagination requests.</param>
    public PaginationFieldAttribute(string inputName)
    {
        InputName = inputName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaginationFieldAttribute"/> class with an input name and entity path.
    /// </summary>
    /// <param name="inputName">The field name accepted in pagination requests.</param>
    /// <param name="entityPath">The entity member path used by generated query expressions.</param>
    public PaginationFieldAttribute(string inputName, string entityPath)
    {
        InputName = inputName;
        EntityPath = entityPath;
    }

    /// <summary>
    /// Gets the field name accepted in pagination requests.
    /// </summary>
    public string? InputName { get; }

    /// <summary>
    /// Gets the entity member path used by generated query expressions.
    /// </summary>
    public string? EntityPath { get; }

    /// <summary>
    /// Gets the filter operations allowed for the field.
    /// </summary>
    public PaginationFilterOperations Filters { get; init; } = PaginationFilterOperations.None;

    /// <summary>
    /// Gets a value indicating whether sorting is allowed for the field.
    /// </summary>
    public bool Sort { get; init; }

    /// <summary>
    /// Gets a value indicating whether grouping validation is allowed for the field.
    /// </summary>
    public bool Group { get; init; }
}

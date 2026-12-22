namespace SecureHive.Pagination;

/// <summary>
/// Marks a type as a pagination profile for source-generated query helpers.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class PaginationProfileAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaginationProfileAttribute"/> class for the attributed entity type.
    /// </summary>
    public PaginationProfileAttribute()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaginationProfileAttribute"/> class for a separate entity type.
    /// </summary>
    /// <param name="entityType">The entity type the profile configures.</param>
    public PaginationProfileAttribute(Type entityType)
    {
        EntityType = entityType;
    }

    /// <summary>
    /// Gets the entity type configured by the profile.
    /// </summary>
    public Type? EntityType { get; }
}

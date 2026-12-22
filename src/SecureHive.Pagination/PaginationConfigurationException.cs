namespace SecureHive.Pagination;

/// <summary>
/// Represents an invalid pagination configuration or request.
/// </summary>
/// <param name="message">The message that describes the configuration error.</param>
public sealed class PaginationConfigurationException(string message) : InvalidOperationException(message);

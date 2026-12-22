namespace SecureHive.Pagination.SampleApi;

public sealed class Customer
{
    public int Id { get; set; }

    public Guid ExternalId { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public bool IsActive { get; set; }

    public decimal Balance { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public CustomerStatus Status { get; set; }

    public string City { get; set; } = string.Empty;
}

public enum CustomerStatus
{
    Pending,
    Active,
    Disabled
}


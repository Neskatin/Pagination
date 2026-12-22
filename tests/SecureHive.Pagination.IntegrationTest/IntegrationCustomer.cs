using Microsoft.EntityFrameworkCore;

namespace SecureHive.Pagination.IntegrationTest;

internal static class IntegrationCustomerFieldNames
{
    public const string Id = "id";
    public const string ExternalId = "externalId";
    public const string DisplayName = "displayName";
    public const string Age = "age";
    public const string Score = "score";
    public const string Active = "active";
    public const string Balance = "balance";
    public const string Rating = "rating";
    public const string Created = "created";
    public const string Registered = "registered";
    public const string LastLogin = "lastLogin";
    public const string Status = "status";
    public const string City = "city";
}

internal sealed class IntegrationCustomer
{
    public int Id { get; init; }

    public Guid ExternalId { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public long Score { get; init; }

    public bool IsActive { get; init; }

    public decimal Balance { get; init; }

    public double Rating { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTimeOffset RegisteredAt { get; init; }

    public DateTime? LastLoginAt { get; init; }

    public IntegrationCustomerStatus Status { get; init; }

    public string City { get; init; } = string.Empty;
}

internal enum IntegrationCustomerStatus
{
    Pending,
    Active,
    Disabled
}

internal sealed class IntegrationDbContext(DbContextOptions<IntegrationDbContext> options) : DbContext(options)
{
    public DbSet<IntegrationCustomer> Customers => Set<IntegrationCustomer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var customer = modelBuilder.Entity<IntegrationCustomer>();
        customer.HasKey(entity => entity.Id);
        customer.Property(entity => entity.Id).ValueGeneratedNever();
        customer.Property(entity => entity.Name).HasMaxLength(128);
        customer.Property(entity => entity.City).HasMaxLength(128);
        customer.Property(entity => entity.Balance).HasPrecision(18, 2);
        customer.Property(entity => entity.Status).HasConversion<string>().HasMaxLength(32);

        if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
        {
            customer.Property(entity => entity.CreatedAt).HasColumnType("timestamp without time zone");
            customer.Property(entity => entity.LastLoginAt).HasColumnType("timestamp without time zone");
        }
    }
}

[PaginationProfile(typeof(IntegrationCustomer))]
[PaginationField(IntegrationCustomerFieldNames.Id, nameof(IntegrationCustomer.Id), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
[PaginationField(IntegrationCustomerFieldNames.ExternalId, nameof(IntegrationCustomer.ExternalId), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In)]
[PaginationField(
    IntegrationCustomerFieldNames.DisplayName,
    nameof(IntegrationCustomer.Name),
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.NotEquals |
              PaginationFilterOperations.Contains |
              PaginationFilterOperations.StartsWith |
              PaginationFilterOperations.EndsWith |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField(
    IntegrationCustomerFieldNames.Age,
    nameof(IntegrationCustomer.Age),
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.GreaterThan |
              PaginationFilterOperations.GreaterThanOrEqual |
              PaginationFilterOperations.LessThan |
              PaginationFilterOperations.LessThanOrEqual |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField(
    IntegrationCustomerFieldNames.Score,
    nameof(IntegrationCustomer.Score),
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.GreaterThanOrEqual |
              PaginationFilterOperations.LessThanOrEqual,
    Sort = true)]
[PaginationField(IntegrationCustomerFieldNames.Active, nameof(IntegrationCustomer.IsActive), Filters = PaginationFilterOperations.Equals)]
[PaginationField(IntegrationCustomerFieldNames.Balance, nameof(IntegrationCustomer.Balance), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.GreaterThanOrEqual)]
[PaginationField(IntegrationCustomerFieldNames.Rating, nameof(IntegrationCustomer.Rating), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.GreaterThanOrEqual)]
[PaginationField(IntegrationCustomerFieldNames.Created, nameof(IntegrationCustomer.CreatedAt), Filters = PaginationFilterOperations.GreaterThanOrEqual | PaginationFilterOperations.LessThan, Sort = true)]
[PaginationField(IntegrationCustomerFieldNames.Registered, nameof(IntegrationCustomer.RegisteredAt), Filters = PaginationFilterOperations.Equals)]
[PaginationField(IntegrationCustomerFieldNames.LastLogin, nameof(IntegrationCustomer.LastLoginAt), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.GreaterThan)]
[PaginationField(IntegrationCustomerFieldNames.Status, nameof(IntegrationCustomer.Status), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In)]
[PaginationField(IntegrationCustomerFieldNames.City, nameof(IntegrationCustomer.City), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
internal static partial class IntegrationCustomerPagination;

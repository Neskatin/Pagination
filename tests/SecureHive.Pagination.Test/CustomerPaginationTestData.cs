using System.Text.Json;
using System.Text.Json.Serialization;
using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

internal static class CustomerPaginationTestData
{
    public static readonly JsonSerializerOptions HttpJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static readonly Guid AlphaId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid BetaId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid GammaId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid DeltaId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    public static int[] ApplyFilter(string field, PaginationFilterOperator filterOperator, object? value)
    {
        var request = new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor { Field = field, Operator = filterOperator, Value = value }
            ],
            Sorts =
            [
                new SortDescriptor { Field = "id" }
            ]
        };

        return CreateCustomers().ApplyRequest(request);
    }

    public static int[] ApplyRequest(this IQueryable<Customer> customers, PaginationRequest request) => CustomerPagination.ApplyToWithoutPaging(customers, request).Select(customer => customer.Id).ToArray();

    public static IQueryable<Customer> CreateCustomers()
    {
        return new[]
        {
            new Customer
            {
                Id = 1,
                ExternalId = AlphaId,
                Name = "Ana",
                Age = 41,
                IsActive = false,
                Balance = 100.50m,
                CreatedAt = new DateTimeOffset(2024, 1, 10, 8, 0, 0, TimeSpan.Zero),
                LastLoginAt = new DateTime(2024, 1, 12, 8, 0, 0, DateTimeKind.Utc),
                Status = CustomerStatus.Pending,
                Address = new CustomerAddress { City = "Bern" }
            },
            new Customer
            {
                Id = 2,
                ExternalId = BetaId,
                Name = "Ben",
                Age = 32,
                IsActive = true,
                Balance = 49.99m,
                CreatedAt = new DateTimeOffset(2024, 2, 14, 8, 0, 0, TimeSpan.Zero),
                LastLoginAt = new DateTime(2024, 3, 20, 8, 0, 0, DateTimeKind.Utc),
                Status = CustomerStatus.Active,
                Address = new CustomerAddress { City = "Zurich" }
            },
            new Customer
            {
                Id = 3,
                ExternalId = GammaId,
                Name = "Ann",
                Age = 25,
                IsActive = false,
                Balance = 10m,
                CreatedAt = new DateTimeOffset(2024, 3, 3, 8, 0, 0, TimeSpan.Zero),
                LastLoginAt = null,
                Status = CustomerStatus.Disabled,
                Address = new CustomerAddress { City = "Basel" }
            },
            new Customer
            {
                Id = 4,
                ExternalId = DeltaId,
                Name = "Anja",
                Age = 36,
                IsActive = true,
                Balance = 50.25m,
                CreatedAt = new DateTimeOffset(2024, 1, 25, 8, 0, 0, TimeSpan.Zero),
                LastLoginAt = new DateTime(2024, 2, 15, 8, 0, 0, DateTimeKind.Utc),
                Status = CustomerStatus.Active,
                Address = new CustomerAddress { City = "Zurich" }
            }
        }.AsQueryable();
    }
}

internal sealed class Customer
{
    public int Id { get; init; }

    public Guid ExternalId { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public bool IsActive { get; init; }

    public decimal Balance { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTime? LastLoginAt { get; init; }

    public CustomerStatus Status { get; init; }

    public CustomerAddress Address { get; init; } = new();
}

internal sealed class CustomerAddress
{
    public string City { get; init; } = string.Empty;
}

internal enum CustomerStatus
{
    Pending,
    Active,
    Disabled
}

[PaginationProfile(typeof(Customer))]
[PaginationField("id", "Id", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
[PaginationField(
    "displayName",
    "Name",
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.NotEquals |
              PaginationFilterOperations.Contains |
              PaginationFilterOperations.StartsWith |
              PaginationFilterOperations.EndsWith |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField(
    "years",
    "Age",
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.GreaterThan |
              PaginationFilterOperations.GreaterThanOrEqual |
              PaginationFilterOperations.LessThan |
              PaginationFilterOperations.LessThanOrEqual |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField("city", "Address.City", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
[PaginationField("externalId", "ExternalId", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In)]
[PaginationField("active", "IsActive", Filters = PaginationFilterOperations.Equals)]
[PaginationField("balance", "Balance", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.GreaterThanOrEqual)]
[PaginationField("created", "CreatedAt", Filters = PaginationFilterOperations.LessThan | PaginationFilterOperations.GreaterThanOrEqual, Sort = true)]
[PaginationField("lastLogin", "LastLoginAt", Filters = PaginationFilterOperations.GreaterThan | PaginationFilterOperations.Equals)]
[PaginationField("status", "Status", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In)]
internal static partial class CustomerPagination;

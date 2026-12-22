namespace SecureHive.Pagination.IntegrationTest;

internal static class IntegrationSeedData
{
    public static readonly Guid AlphaId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid BetaId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid GammaId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid DeltaId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid EpsilonId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");

    public static IntegrationCustomer[] CreateCustomers() =>
    [
        new IntegrationCustomer
        {
            Id = 1,
            ExternalId = AlphaId,
            Name = "Ana",
            Age = 41,
            Score = 1_000_000_001,
            IsActive = false,
            Balance = 100.50m,
            Rating = 4.8d,
            CreatedAt = new DateTime(2024, 1, 10, 8, 0, 0, DateTimeKind.Unspecified),
            RegisteredAt = new DateTimeOffset(2024, 1, 10, 8, 0, 0, TimeSpan.Zero),
            LastLoginAt = new DateTime(2024, 1, 12, 8, 0, 0, DateTimeKind.Unspecified),
            Status = IntegrationCustomerStatus.Pending,
            City = "Bern"
        },
        new IntegrationCustomer
        {
            Id = 2,
            ExternalId = BetaId,
            Name = "Ben",
            Age = 32,
            Score = 1_000_000_002,
            IsActive = true,
            Balance = 49.99m,
            Rating = 4.1d,
            CreatedAt = new DateTime(2024, 2, 14, 8, 0, 0, DateTimeKind.Unspecified),
            RegisteredAt = new DateTimeOffset(2024, 2, 14, 8, 0, 0, TimeSpan.Zero),
            LastLoginAt = new DateTime(2024, 3, 20, 8, 0, 0, DateTimeKind.Unspecified),
            Status = IntegrationCustomerStatus.Active,
            City = "Zurich"
        },
        new IntegrationCustomer
        {
            Id = 3,
            ExternalId = GammaId,
            Name = "Ann",
            Age = 25,
            Score = 1_000_000_003,
            IsActive = false,
            Balance = 10m,
            Rating = 3.9d,
            CreatedAt = new DateTime(2024, 3, 3, 8, 0, 0, DateTimeKind.Unspecified),
            RegisteredAt = new DateTimeOffset(2024, 3, 3, 8, 0, 0, TimeSpan.Zero),
            LastLoginAt = null,
            Status = IntegrationCustomerStatus.Disabled,
            City = "Basel"
        },
        new IntegrationCustomer
        {
            Id = 4,
            ExternalId = DeltaId,
            Name = "Anja",
            Age = 36,
            Score = 1_000_000_004,
            IsActive = true,
            Balance = 50.25m,
            Rating = 4.6d,
            CreatedAt = new DateTime(2024, 1, 25, 8, 0, 0, DateTimeKind.Unspecified),
            RegisteredAt = new DateTimeOffset(2024, 1, 25, 8, 0, 0, TimeSpan.Zero),
            LastLoginAt = new DateTime(2024, 2, 15, 8, 0, 0, DateTimeKind.Unspecified),
            Status = IntegrationCustomerStatus.Active,
            City = "Zurich"
        },
        new IntegrationCustomer
        {
            Id = 5,
            ExternalId = EpsilonId,
            Name = "Eva",
            Age = 29,
            Score = 1_000_000_005,
            IsActive = true,
            Balance = 75.00m,
            Rating = 4.6d,
            CreatedAt = new DateTime(2024, 4, 1, 8, 0, 0, DateTimeKind.Unspecified),
            RegisteredAt = new DateTimeOffset(2024, 4, 1, 8, 0, 0, TimeSpan.Zero),
            LastLoginAt = new DateTime(2024, 4, 2, 8, 0, 0, DateTimeKind.Unspecified),
            Status = IntegrationCustomerStatus.Active,
            City = "Aarau"
        }
    ];
}

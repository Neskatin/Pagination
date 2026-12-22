using Microsoft.EntityFrameworkCore;

namespace SecureHive.Pagination.SampleApi;

public static class SeedData
{
    public static async Task EnsureSeededAsync(AppDbContext db)
    {
        if (await db.Customers.AnyAsync())
        {
            return;
        }

        db.Customers.AddRange(
            new Customer
            {
                ExternalId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Ana",
                Age = 41,
                IsActive = false,
                Balance = 100.50m,
                CreatedAt = new DateTimeOffset(2024, 1, 10, 8, 0, 0, TimeSpan.Zero),
                Status = CustomerStatus.Pending,
                City = "Bern"
            },
            new Customer
            {
                ExternalId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Ben",
                Age = 32,
                IsActive = true,
                Balance = 49.99m,
                CreatedAt = new DateTimeOffset(2024, 2, 14, 8, 0, 0, TimeSpan.Zero),
                Status = CustomerStatus.Active,
                City = "Zurich"
            },
            new Customer
            {
                ExternalId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Name = "Ann",
                Age = 25,
                IsActive = false,
                Balance = 10m,
                CreatedAt = new DateTimeOffset(2024, 3, 3, 8, 0, 0, TimeSpan.Zero),
                Status = CustomerStatus.Disabled,
                City = "Basel"
            },
            new Customer
            {
                ExternalId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                Name = "Anja",
                Age = 36,
                IsActive = true,
                Balance = 50.25m,
                CreatedAt = new DateTimeOffset(2024, 1, 25, 8, 0, 0, TimeSpan.Zero),
                Status = CustomerStatus.Active,
                City = "Zurich"
            });

        await db.SaveChangesAsync();
    }
}

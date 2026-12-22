using Microsoft.EntityFrameworkCore;

namespace SecureHive.Pagination.SampleApi;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(customer => customer.Id);
            entity.Property(customer => customer.ExternalId).IsRequired();
            entity.Property(customer => customer.Name).HasMaxLength(100).IsRequired();
            entity.Property(customer => customer.City).HasMaxLength(100).IsRequired();
            entity.Property(customer => customer.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
            entity.Property(customer => customer.Balance).HasPrecision(18, 2);
        });
    }
}


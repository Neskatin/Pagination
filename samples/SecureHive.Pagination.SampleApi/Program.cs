using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SecureHive.Pagination;
using SecureHive.Pagination.SampleApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? "Host=localhost;Port=5432;Database=pagination_sample;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.EnsureSeededAsync(db);
}

app.MapGet("/", () => Results.Ok(new { name = "SecureHive Pagination Sample API" }));

app.MapPost("/customers/search", (PaginationRequest request, AppDbContext db) =>
{
    try
    {
        var result = CustomerPagination.ToPagedResult(db.Customers.AsNoTracking(), request);
        return Results.Ok(result);
    }
    catch (PaginationConfigurationException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.MapPost("/customers/search/keyset", (KeysetPaginationRequest request, AppDbContext db) =>
{
    try
    {
        var result = CustomerPagination.ToKeysetPagedResult(db.Customers.AsNoTracking(), request);
        return Results.Ok(result);
    }
    catch (PaginationConfigurationException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.Run();

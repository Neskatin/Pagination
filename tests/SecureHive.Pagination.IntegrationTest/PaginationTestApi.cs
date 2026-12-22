using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace SecureHive.Pagination.IntegrationTest;

internal sealed class PaginationTestApi : IAsyncDisposable
{
    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly WebApplication app;

    private PaginationTestApi(WebApplication app, HttpClient client)
    {
        this.app = app;
        Client = client;
    }

    public HttpClient Client { get; }

    public static async Task<PaginationTestApi> StartAsync(Action<DbContextOptionsBuilder> configureDatabase)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            EnvironmentName = "Testing"
        });

        builder.WebHost.UseTestServer();
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
        builder.Services.AddDbContext<IntegrationDbContext>(configureDatabase);

        var app = builder.Build();
        MapEndpoints(app);
        await app.StartAsync();

        return new PaginationTestApi(app, app.GetTestClient());
    }

    public async Task<PagedResult<IntegrationCustomer>> PostOffsetAsync(PaginationRequest request)
    {
        var response = await Client.PostAsJsonAsync("/customers/offset", request, JsonOptions);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<PagedResult<IntegrationCustomer>>(JsonOptions)
               ?? throw new InvalidOperationException("Offset response was empty.");
    }

    public async Task<KeysetPagedResult<IntegrationCustomer>> PostKeysetAsync(KeysetPaginationRequest request)
    {
        var response = await Client.PostAsJsonAsync("/customers/keyset", request, JsonOptions);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<KeysetPagedResult<IntegrationCustomer>>(JsonOptions)
               ?? throw new InvalidOperationException("Keyset response was empty.");
    }

    public async Task<HttpStatusCode> PostOffsetStatusAsync(PaginationRequest request)
    {
        using var response = await Client.PostAsJsonAsync("/customers/offset", request, JsonOptions);
        return response.StatusCode;
    }

    public async Task<HttpStatusCode> PostValidateStatusAsync(PaginationRequest request)
    {
        using var response = await Client.PostAsJsonAsync("/customers/validate", request, JsonOptions);
        return response.StatusCode;
    }

    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await app.DisposeAsync();
    }

    private static void MapEndpoints(WebApplication app)
    {
        app.MapPost("/customers/offset", (PaginationRequest request, IntegrationDbContext db) =>
        {
            return Results.Ok(IntegrationCustomerPagination.ToPagedResult(db.Customers.AsNoTracking(), request));
        });

        app.MapPost("/customers/keyset", (KeysetPaginationRequest request, IntegrationDbContext db) =>
        {
            return Results.Ok(IntegrationCustomerPagination.ToKeysetPagedResult(db.Customers.AsNoTracking(), request));
        });

        app.MapPost("/customers/validate", (PaginationRequest request) =>
        {
            try
            {
                IntegrationCustomerPagination.Validate(request);
                return Results.NoContent();
            }
            catch (PaginationConfigurationException exception)
            {
                return Results.BadRequest(new { exception.Message });
            }
        });
    }
}

# SecureHive.Pagination

[![PR Validation](https://github.com/Neskatin/Pagination/actions/workflows/pr.yml/badge.svg)](https://github.com/Neskatin/Pagination/actions/workflows/pr.yml)
[![Nightly](https://github.com/Neskatin/Pagination/actions/workflows/nightly.yml/badge.svg)](https://github.com/Neskatin/Pagination/actions/workflows/nightly.yml)
[![Deployment](https://github.com/Neskatin/Pagination/actions/workflows/deployment.yml/badge.svg)](https://github.com/Neskatin/Pagination/actions/workflows/deployment.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Source-generated pagination, filtering, sorting, keyset pagination, and request validation for `IQueryable<TEntity>` queries.

The library lets your frontend send a generic pagination request while your backend controls exactly which fields and operations are allowed. The source generator emits profile-specific query code, so configured fields become direct member access such as `entity.Name` or `entity.Address.City` instead of runtime string-based property lookup.

## Installation

The package is published to [GitHub Packages](https://github.com/Neskatin/Pagination/packages).

```xml
<PackageReference Include="SecureHive.Pagination" Version="x.y.z" />
```

It contains the request/result DTOs, attributes, enums, and runtime conversion helpers, plus the source generator that emits the strongly typed pagination code at compile time.

When upgrading from 1.0.0, remove the `SecureHive.Pagination.Generator` package reference. The generator is now included in the main package, and the separate package no longer receives updates.

The package does not depend on EF Core. The generated methods work with `IQueryable<TEntity>`, so they can be used with EF Core or other LINQ providers that can translate the generated query.

Native AOT is not supported: the generated methods compose queries at runtime, which [EF Core does not support under Native AOT](https://learn.microsoft.com/en-us/ef/core/performance/nativeaot-and-precompiled-queries).

## Configure Fields

You can configure pagination in two ways:

- Put attributes directly on the entity.
- Keep the entity clean and define a separate pagination profile class.

Both styles generate the same kind of methods and can be used side by side.

### Entity Attribute Style

Use this style when you are fine with pagination metadata on your entity.

```csharp
using System.Text.Json.Serialization;
using SecureHive.Pagination;

[PaginationProfile]
public sealed partial class Customer
{
    [PaginationField(Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
    public int Id { get; init; }

    [JsonPropertyName("fullName")]
    [PaginationField("name", Filters = PaginationFilterOperations.Contains | PaginationFilterOperations.StartsWith, Sort = true)]
    public string Name { get; init; } = string.Empty;

    [PaginationField(Filters = PaginationFilterOperations.GreaterThanOrEqual | PaginationFilterOperations.LessThanOrEqual, Sort = true)]
    public int Age { get; init; }

    [PaginationField("country", nameof(CustomerAddress.Country), Filters = PaginationFilterOperations.Equals)]
    public CustomerAddress Address { get; init; } = new();
}

public sealed class CustomerAddress
{
    [PaginationField("city", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
    public string City { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;
}
```

Notes:

- `[PaginationProfile]` on the entity tells the generator to create pagination methods on that partial entity type.
- `[PaginationField]` without arguments uses the property name as both the frontend field name and the entity path.
- `[PaginationField("name")]` maps the frontend field `name` to the current property.
- `[PaginationField("country", nameof(CustomerAddress.Country))]` on `Address` maps the frontend field `country` to `Address.Country`.
- Nested types are scanned, so `[PaginationField("city")]` on `CustomerAddress.City` maps to `Address.City`.
- Pagination attributes do not affect JSON serialization. Use normal JSON attributes such as `[JsonPropertyName]` independently.

The generated methods are available on `Customer`:

```csharp
var result = Customer.ToPagedResult(db.Customers.AsNoTracking(), request);
```

### Separate Profile Style

Use this style when you do not want pagination attributes on your entity.

```csharp
using SecureHive.Pagination;

[PaginationProfile(typeof(Customer))]
[PaginationField("id", nameof(Customer.Id), Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
[PaginationField(
    "name",
    nameof(Customer.Name),
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.Contains |
              PaginationFilterOperations.StartsWith |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField("city", "Address.City", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
public static partial class CustomerPagination;
```

The generated methods are available on `CustomerPagination`:

```csharp
var result = CustomerPagination.ToPagedResult(db.Customers.AsNoTracking(), request);
```

## Use In An API

Minimal API example:

```csharp
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SecureHive.Pagination;

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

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
```

`JsonStringEnumConverter` is recommended so clients can send operators as strings, for example `"StartsWith"` instead of numeric enum values.

## Offset Pagination Request

`PaginationRequest` supports paging, filters, sorts, and group validation.

```json
{
  "page": 1,
  "pageSize": 25,
  "filters": [
    {
      "field": "name",
      "operator": "StartsWith",
      "value": "An"
    },
    {
      "field": "city",
      "operator": "In",
      "value": ["Bern", "Zurich"]
    }
  ],
  "sorts": [
    {
      "field": "age",
      "descending": true
    }
  ],
  "groups": [
    {
      "field": "city"
    }
  ]
}
```

Response:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 25,
  "totalCount": 0,
  "totalPages": 0
}
```

## Keyset Pagination Request

Use `KeysetPaginationRequest` for cursor-based pagination. It requires at least one configured sort field.

First page:

```json
{
  "pageSize": 25,
  "filters": [],
  "sorts": [
    {
      "field": "city"
    },
    {
      "field": "id"
    }
  ],
  "groups": []
}
```

Next page with a composite cursor:

```json
{
  "pageSize": 25,
  "after": {
    "values": [
      {
        "field": "city",
        "value": "Bern"
      },
      {
        "field": "id",
        "value": 10
      }
    ]
  },
  "filters": [],
  "sorts": [
    {
      "field": "city"
    },
    {
      "field": "id"
    }
  ],
  "groups": []
}
```

The cursor values must use the same field order as `sorts`.

Response:

```json
{
  "items": [],
  "pageSize": 25,
  "next": null,
  "previous": null,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Generated Methods

Every profile generates:

- `ApplyTo(query, request)`: applies filters, sorting, and offset paging.
- `ApplyToWithoutPaging(query, request)`: applies filters and sorting only.
- `ToPagedResult(query, request)`: returns `PagedResult<TEntity>` with items and total count.
- `ToKeysetPagedResult(query, request)`: returns `KeysetPagedResult<TEntity>` with cursor metadata.
- `Validate(PaginationRequest request)`: validates offset request fields and operators.
- `Validate(KeysetPaginationRequest request)`: validates keyset request fields, operators, sorting, grouping, and cursors.
- `GetFields()`: returns the configured field metadata.

## Supported Filter Operators

Configure allowed operators per field with `PaginationFilterOperations`.

- `Equals`
- `NotEquals`
- `Contains`
- `StartsWith`
- `EndsWith`
- `GreaterThan`
- `GreaterThanOrEqual`
- `LessThan`
- `LessThanOrEqual`
- `In`

Only configured operations are accepted. For example, a field configured with `Equals` rejects `Contains`.

## Field Mapping

Frontend field names do not need to match entity property names.

```csharp
[PaginationField("displayName", nameof(Customer.Name), Sort = true)]
```

The client sends:

```json
{
  "field": "displayName"
}
```

The generated query uses:

```csharp
entity.Name
```

Nested paths are supported:

```csharp
[PaginationField("city", "Address.City", Filters = PaginationFilterOperations.Equals)]
```

The generated query uses:

```csharp
entity.Address.City
```

## Validation And Safety

The backend configuration is the source of truth. Requests are rejected when they reference:

- an unknown filter field
- a filter operator that is not allowed for that field
- a sort field that is not configured for sorting
- a group field that is not configured for grouping
- an invalid keyset cursor

The generated code does not dynamically build property access from request strings. Request field names are matched against generated switch cases, and each case uses compile-time member access.

## Grouping

`GroupDescriptor` fields are validated by the generated profile, but the library does not shape grouped result DTOs for you. This lets you safely accept or reject grouping requests, then build the aggregation shape that your API needs.

## Sample

A Minimal API sample using PostgreSQL is available in:

```text
samples/SecureHive.Pagination.SampleApi
```

The sample includes an `.http` file with offset pagination, keyset pagination, composite cursor, filter, sort, and validation examples.

## Development

Requires the .NET SDK pinned in `global.json` and a running Docker engine for the integration tests (PostgreSQL and SQL Server via Testcontainers). Run all checks (build, test, lint, license) with:

```bash
make check
```

See [CONTRIBUTING.md](CONTRIBUTING.md) and [CHANGELOG.md](CHANGELOG.md).

## License

This project is licensed under the [MIT License](LICENSE).

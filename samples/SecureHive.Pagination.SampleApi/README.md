# Pagination Sample API

Run PostgreSQL:

```bash
docker compose -f samples/SecureHive.Pagination.SampleApi/docker-compose.yml up -d
```

Run the Minimal API:

```bash
dotnet run --project samples/SecureHive.Pagination.SampleApi --urls http://localhost:5000
```

Use `SecureHive.Pagination.SampleApi.http` to send sample requests.

The sample exposes:

- `POST /customers/search` for offset pagination with `PaginationRequest`.
- `POST /customers/search/keyset` for keyset pagination with `KeysetPaginationRequest`.

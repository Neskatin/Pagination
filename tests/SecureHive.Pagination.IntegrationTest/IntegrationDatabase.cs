using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Respawn;
using Testcontainers.MsSql;
using Testcontainers.PostgreSql;

namespace SecureHive.Pagination.IntegrationTest;

public enum IntegrationDatabaseProvider
{
    PostgreSql,
    MsSql,
    Sqlite
}

public sealed class IntegrationDatabase : IAsyncDisposable
{
    private readonly PostgreSqlContainer? postgreSql;
    private readonly MsSqlContainer? msSql;
    private readonly string? sqlitePath;
    private Respawner? respawner;

    private IntegrationDatabase(
        IntegrationDatabaseProvider provider,
        string displayName,
        string connectionString,
        PostgreSqlContainer? postgreSql = null,
        MsSqlContainer? msSql = null,
        string? sqlitePath = null)
    {
        Provider = provider;
        DisplayName = displayName;
        ConnectionString = connectionString;
        this.postgreSql = postgreSql;
        this.msSql = msSql;
        this.sqlitePath = sqlitePath;
    }

    public IntegrationDatabaseProvider Provider { get; }

    public string DisplayName { get; }

    public string ConnectionString { get; }

    public static async Task<IntegrationDatabase> StartAsync(IntegrationDatabaseProvider provider)
    {
        return provider switch
        {
            IntegrationDatabaseProvider.PostgreSql => await StartPostgreSqlAsync(),
            IntegrationDatabaseProvider.MsSql => await StartMsSqlAsync(),
            IntegrationDatabaseProvider.Sqlite => await StartSqliteAsync(),
            _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, null)
        };
    }

    public void Configure(DbContextOptionsBuilder options)
    {
        switch (Provider)
        {
            case IntegrationDatabaseProvider.PostgreSql:
                options.UseNpgsql(ConnectionString);
                break;
            case IntegrationDatabaseProvider.MsSql:
                options.UseSqlServer(ConnectionString);
                break;
            case IntegrationDatabaseProvider.Sqlite:
                options.UseSqlite(ConnectionString);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(Provider), Provider, null);
        }
    }

    public async Task ResetAndSeedAsync()
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        respawner ??= await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = GetDbAdapter()
        });

        await respawner.ResetAsync(connection);

        var options = new DbContextOptionsBuilder<IntegrationDbContext>();
        Configure(options);
        await using var db = new IntegrationDbContext(options.Options);
        db.Customers.AddRange(IntegrationSeedData.CreateCustomers());
        await db.SaveChangesAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (postgreSql is not null)
        {
            await postgreSql.DisposeAsync();
        }

        if (msSql is not null)
        {
            await msSql.DisposeAsync();
        }

        if (sqlitePath is not null && File.Exists(sqlitePath))
        {
            File.Delete(sqlitePath);
        }
    }

    private static async Task<IntegrationDatabase> StartPostgreSqlAsync()
    {
        var container = new PostgreSqlBuilder("postgres:18-alpine")
            .WithDatabase("pagination")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await container.StartAsync();
        var database = new IntegrationDatabase(IntegrationDatabaseProvider.PostgreSql, "PostgreSQL", container.GetConnectionString(), postgreSql: container);
        await database.EnsureCreatedAsync();
        return database;
    }

    private static async Task<IntegrationDatabase> StartMsSqlAsync()
    {
        var container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("yourStrong(!)Password")
            .Build();

        await container.StartAsync();
        var database = new IntegrationDatabase(IntegrationDatabaseProvider.MsSql, "MSSQL", container.GetConnectionString(), msSql: container);
        await database.EnsureCreatedAsync();
        return database;
    }

    private static async Task<IntegrationDatabase> StartSqliteAsync()
    {
        var path = Path.Combine(Path.GetTempPath(), $"pagination-integration-{Guid.NewGuid():N}.db");
        var database = new IntegrationDatabase(IntegrationDatabaseProvider.Sqlite, "SQLite", $"Data Source={path}", sqlitePath: path);
        await database.EnsureCreatedAsync();
        return database;
    }

    private async Task EnsureCreatedAsync()
    {
        var options = new DbContextOptionsBuilder<IntegrationDbContext>();
        Configure(options);
        await using var db = new IntegrationDbContext(options.Options);
        await db.Database.EnsureCreatedAsync();
    }

    private DbConnection CreateConnection()
    {
        return Provider switch
        {
            IntegrationDatabaseProvider.PostgreSql => new NpgsqlConnection(ConnectionString),
            IntegrationDatabaseProvider.MsSql => new Microsoft.Data.SqlClient.SqlConnection(ConnectionString),
            IntegrationDatabaseProvider.Sqlite => new SqliteConnection(ConnectionString),
            _ => throw new ArgumentOutOfRangeException(nameof(Provider), Provider, null)
        };
    }

    private IDbAdapter GetDbAdapter()
    {
        return Provider switch
        {
            IntegrationDatabaseProvider.PostgreSql => DbAdapter.Postgres,
            IntegrationDatabaseProvider.MsSql => DbAdapter.SqlServer,
            IntegrationDatabaseProvider.Sqlite => DbAdapter.Sqlite,
            _ => throw new ArgumentOutOfRangeException(nameof(Provider), Provider, null)
        };
    }
}

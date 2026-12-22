namespace SecureHive.Pagination.IntegrationTest;

public sealed class DatabaseIntegrationFixture : IAsyncLifetime
{
    private IReadOnlyDictionary<IntegrationDatabaseProvider, IntegrationDatabase>? databases;

    public async ValueTask InitializeAsync()
    {
        var postgreSql = IntegrationDatabase.StartAsync(IntegrationDatabaseProvider.PostgreSql);
        var msSql = IntegrationDatabase.StartAsync(IntegrationDatabaseProvider.MsSql);
        var sqlite = IntegrationDatabase.StartAsync(IntegrationDatabaseProvider.Sqlite);

        await Task.WhenAll(postgreSql, msSql, sqlite);

        databases = new Dictionary<IntegrationDatabaseProvider, IntegrationDatabase>
        {
            [IntegrationDatabaseProvider.PostgreSql] = await postgreSql,
            [IntegrationDatabaseProvider.MsSql] = await msSql,
            [IntegrationDatabaseProvider.Sqlite] = await sqlite
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (databases is null)
        {
            return;
        }

        foreach (var database in databases.Values)
        {
            await database.DisposeAsync();
        }
    }

    public IntegrationDatabase GetDatabase(IntegrationDatabaseProvider provider)
    {
        if (databases is null)
        {
            throw new InvalidOperationException("The database integration fixture has not been initialized.");
        }

        return databases[provider];
    }
}

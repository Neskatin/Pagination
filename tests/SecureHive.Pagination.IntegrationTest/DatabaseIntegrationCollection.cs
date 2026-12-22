namespace SecureHive.Pagination.IntegrationTest;

[CollectionDefinition(nameof(DatabaseIntegrationCollection), DisableParallelization = true)]
public sealed class DatabaseIntegrationCollection : ICollectionFixture<DatabaseIntegrationFixture>;

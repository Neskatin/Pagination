using System.Net;
using JetBrains.Annotations;

namespace SecureHive.Pagination.IntegrationTest;

[TestSubject(typeof(IntegrationCustomerPagination))]
[Collection(nameof(DatabaseIntegrationCollection))]
public sealed class PaginationApiDatabaseTests
{
    private readonly DatabaseIntegrationFixture fixture;

    public PaginationApiDatabaseTests(DatabaseIntegrationFixture fixture)
    {
        this.fixture = fixture;
    }

    public static TheoryData<IntegrationDatabaseProvider> Providers =>
    [
        IntegrationDatabaseProvider.PostgreSql,
        IntegrationDatabaseProvider.MsSql,
        IntegrationDatabaseProvider.Sqlite
    ];

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostOffset_CommonDataTypeFilters_ReturnsFilteredItems(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);

        var request = new PaginationRequest
        {
            Page = 1,
            PageSize = 10,
            Filters =
            [
                Filter(IntegrationCustomerFieldNames.ExternalId, PaginationFilterOperator.Equals, IntegrationSeedData.AlphaId),
                Filter(IntegrationCustomerFieldNames.DisplayName, PaginationFilterOperator.StartsWith, "A"),
                Filter(IntegrationCustomerFieldNames.Age, PaginationFilterOperator.GreaterThanOrEqual, 40),
                Filter(IntegrationCustomerFieldNames.Score, PaginationFilterOperator.LessThanOrEqual, 1_000_000_001L),
                Filter(IntegrationCustomerFieldNames.Active, PaginationFilterOperator.Equals, false),
                Filter(IntegrationCustomerFieldNames.Balance, PaginationFilterOperator.Equals, 100.50m),
                Filter(IntegrationCustomerFieldNames.Rating, PaginationFilterOperator.GreaterThanOrEqual, 4.8d),
                Filter(IntegrationCustomerFieldNames.Created, PaginationFilterOperator.GreaterThanOrEqual, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified)),
                Filter(IntegrationCustomerFieldNames.Created, PaginationFilterOperator.LessThan, new DateTime(2024, 2, 1, 0, 0, 0, DateTimeKind.Unspecified)),
                Filter(IntegrationCustomerFieldNames.Registered, PaginationFilterOperator.Equals, new DateTimeOffset(2024, 1, 10, 8, 0, 0, TimeSpan.Zero)),
                Filter(IntegrationCustomerFieldNames.LastLogin, PaginationFilterOperator.GreaterThan, new DateTime(2024, 1, 11, 0, 0, 0, DateTimeKind.Unspecified)),
                Filter(IntegrationCustomerFieldNames.Status, PaginationFilterOperator.Equals, IntegrationCustomerStatus.Pending),
                Filter(IntegrationCustomerFieldNames.City, PaginationFilterOperator.Equals, "Bern")
            ],
            Sorts = [Sort(IntegrationCustomerFieldNames.Id)]
        };

        var result = await api.PostOffsetAsync(request);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal([1], result.Items.Select(item => item.Id).ToArray());
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostOffset_NullableDateFilter_ReturnsNullItems(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);

        var request = new PaginationRequest
        {
            Page = 1,
            PageSize = 10,
            Filters = [Filter(IntegrationCustomerFieldNames.LastLogin, PaginationFilterOperator.Equals, null)],
            Sorts = [Sort(IntegrationCustomerFieldNames.Id)]
        };

        var result = await api.PostOffsetAsync(request);

        Assert.Equal([3], result.Items.Select(item => item.Id).ToArray());
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostOffset_SortingAndPaging_ReturnsRequestedPage(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);

        var request = new PaginationRequest
        {
            Page = 2,
            PageSize = 2,
            Sorts = [Sort(IntegrationCustomerFieldNames.Age, descending: true)]
        };

        var result = await api.PostOffsetAsync(request);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal([2, 5], result.Items.Select(item => item.Id).ToArray());
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostKeyset_SingleSortValue_ReturnsNextPage(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var firstRequest = new KeysetPaginationRequest
        {
            PageSize = 2,
            Sorts = [Sort(IntegrationCustomerFieldNames.Age)]
        };

        var firstPage = await api.PostKeysetAsync(firstRequest);
        var secondPage = await api.PostKeysetAsync(firstRequest with { After = firstPage.Next });

        Assert.Equal([3, 5], firstPage.Items.Select(item => item.Id).ToArray());
        Assert.Equal([2, 4], secondPage.Items.Select(item => item.Id).ToArray());
        Assert.True(firstPage.HasNextPage);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostKeyset_MultipleSortValues_ReturnsNextPage(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var firstRequest = new KeysetPaginationRequest
        {
            PageSize = 2,
            Sorts =
            [
                Sort(IntegrationCustomerFieldNames.City),
                Sort(IntegrationCustomerFieldNames.Id)
            ]
        };

        var firstPage = await api.PostKeysetAsync(firstRequest);
        var secondPage = await api.PostKeysetAsync(firstRequest with { After = firstPage.Next });

        Assert.Equal([5, 3], firstPage.Items.Select(item => item.Id).ToArray());
        Assert.Equal([1, 2], secondPage.Items.Select(item => item.Id).ToArray());
        Assert.Equal(2, firstPage.Next?.Values.Count);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostValidate_GroupingAllowedField_ReturnsNoContent(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var request = new PaginationRequest
        {
            Groups = [new GroupDescriptor { Field = IntegrationCustomerFieldNames.City }]
        };

        var status = await api.PostValidateStatusAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, status);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostValidate_GroupingDeniedField_ReturnsBadRequest(IntegrationDatabaseProvider provider)
    {
        var database = fixture.GetDatabase(provider);
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var request = new PaginationRequest
        {
            Groups = [new GroupDescriptor { Field = IntegrationCustomerFieldNames.DisplayName }]
        };

        var status = await api.PostValidateStatusAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, status);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostKeyset_BeforeCursor_ReturnsImmediatelyPrecedingPage(IntegrationDatabaseProvider provider)
    {
        // Arrange
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            Before = new KeysetCursor
            {
                Values = [new KeysetCursorValue { Field = IntegrationCustomerFieldNames.Id, Value = 5 }]
            },
            Sorts = [Sort(IntegrationCustomerFieldNames.Id)]
        };

        // Act
        var result = await api.PostKeysetAsync(request);

        // Assert
        Assert.Equal([3, 4], result.Items.Select(item => item.Id).ToArray());
        Assert.True(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
    }

    [Theory]
    [MemberData(nameof(Providers))]
    public async Task PostOffset_OffsetExceedsIntRange_ReturnsEmptyItems(IntegrationDatabaseProvider provider)
    {
        // Arrange
        var database = fixture.GetDatabase(provider);
        await database.ResetAndSeedAsync();
        await using var api = await PaginationTestApi.StartAsync(database.Configure);
        var request = new PaginationRequest
        {
            Page = int.MaxValue,
            PageSize = 2,
            Sorts = [Sort(IntegrationCustomerFieldNames.Id)]
        };

        // Act
        var result = await api.PostOffsetAsync(request);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(5, result.TotalCount);
    }

    private static FilterDescriptor Filter(string field, PaginationFilterOperator filterOperator, object? value) =>
        new()
        {
            Field = field,
            Operator = filterOperator,
            Value = value
        };

    private static SortDescriptor Sort(string field, bool descending = false) =>
        new()
        {
            Field = field,
            Descending = descending
        };
}

using System.Linq.Expressions;
using System.Text.Json;
using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(CustomerPagination))]
[TestSubject(typeof(PaginationValueConverter))]
public sealed class FilteringTests
{
    [Fact]
    public void ApplyToWithoutPaging_StringFilterOperators_ReturnsMatchingResults()
    {
        Assert.Equal([1], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.Equals, "Ana"));
        Assert.Equal([1, 3, 4], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.NotEquals, "Ben"));
        Assert.Equal([1, 3, 4], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.StartsWith, "An"));
        Assert.Equal([1, 2, 3, 4], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.Contains, "n"));
        Assert.Equal([1, 4], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.EndsWith, "a"));
        Assert.Equal([2, 3], CustomerPaginationTestData.ApplyFilter("displayName", PaginationFilterOperator.In, new[] { "Ben", "Ann" }));
    }

    [Fact]
    public void ApplyToWithoutPaging_NumericRangeFilterOperators_ReturnsMatchingResults()
    {
        Assert.Equal([2], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.Equals, 32));
        Assert.Equal([1, 4], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.GreaterThan, 32));
        Assert.Equal([1, 2, 4], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.GreaterThanOrEqual, 32));
        Assert.Equal([3], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.LessThan, 32));
        Assert.Equal([2, 3], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.LessThanOrEqual, 32));
        Assert.Equal([1, 3], CustomerPaginationTestData.ApplyFilter("years", PaginationFilterOperator.In, new[] { 41, 25 }));
    }

    [Fact]
    public void ApplyToWithoutPaging_FrontendScalarValues_ConvertsToMemberTypes()
    {
        Assert.Equal([1], CustomerPaginationTestData.ApplyFilter("externalId", PaginationFilterOperator.Equals, CustomerPaginationTestData.AlphaId.ToString()));
        Assert.Equal([1, 3], CustomerPaginationTestData.ApplyFilter("externalId", PaginationFilterOperator.In, new[] { CustomerPaginationTestData.AlphaId.ToString(), CustomerPaginationTestData.GammaId.ToString() }));
        Assert.Equal([2, 4], CustomerPaginationTestData.ApplyFilter("active", PaginationFilterOperator.Equals, true));
        Assert.Equal([1, 4], CustomerPaginationTestData.ApplyFilter("balance", PaginationFilterOperator.GreaterThanOrEqual, "50.25"));
        Assert.Equal([1, 4], CustomerPaginationTestData.ApplyFilter("created", PaginationFilterOperator.LessThan, "2024-02-01T00:00:00Z"));
        Assert.Equal([2], CustomerPaginationTestData.ApplyFilter("lastLogin", PaginationFilterOperator.GreaterThan, "2024-03-01T00:00:00Z"));
        Assert.Equal([2, 4], CustomerPaginationTestData.ApplyFilter("status", PaginationFilterOperator.Equals, "Active"));
    }

    [Fact]
    public void ApplyToWithoutPaging_JsonStringScalarValues_ConvertsToMemberTypes()
    {
        var request = JsonSerializer.Deserialize<PaginationRequest>(
            """
            {
              "filters": [
                {
                  "field": "balance",
                  "operator": "GreaterThanOrEqual",
                  "value": "50.25"
                },
                {
                  "field": "created",
                  "operator": "LessThan",
                  "value": "2024-02-01T00:00:00Z"
                }
              ],
              "sorts": [
                {
                  "field": "id"
                }
              ]
            }
            """,
            CustomerPaginationTestData.HttpJsonOptions)!;

        var result = CustomerPaginationTestData.CreateCustomers().ApplyRequest(request);

        Assert.Equal([1, 4], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_JsonStringArrayValues_ConvertsToMemberTypes()
    {
        var request = JsonSerializer.Deserialize<PaginationRequest>(
            """
            {
              "filters": [
                {
                  "field": "externalId",
                  "operator": "In",
                  "value": [
                    "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
                    "cccccccc-cccc-cccc-cccc-cccccccccccc"
                  ]
                }
              ],
              "sorts": [
                {
                  "field": "id"
                }
              ]
            }
            """,
            CustomerPaginationTestData.HttpJsonOptions)!;

        var result = CustomerPaginationTestData.CreateCustomers().ApplyRequest(request);

        Assert.Equal([1, 3], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_JsonArrayInFilter_ReturnsMatchingResults()
    {
        using var document = JsonDocument.Parse("""["Zurich","Basel"]""");
        var value = document.RootElement.Clone();

        var result = CustomerPaginationTestData.ApplyFilter("city", PaginationFilterOperator.In, value);

        Assert.Equal([2, 3, 4], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_MultipleFilters_ReturnsAndMatchedResults()
    {
        var request = new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor { Field = "city", Operator = PaginationFilterOperator.Equals, Value = "Zurich" },
                new FilterDescriptor { Field = "active", Operator = PaginationFilterOperator.Equals, Value = true }
            ]
        };

        var result = CustomerPaginationTestData.CreateCustomers().ApplyRequest(request);

        Assert.Equal([2, 4], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_NullFilterValue_ReturnsNullableMemberMatches()
    {
        var result = CustomerPaginationTestData.ApplyFilter("lastLogin", PaginationFilterOperator.Equals, null);

        Assert.Equal([3], result);
    }

    [Theory]
    [InlineData(PaginationFilterOperator.Equals, "1", new[] { 2, 4 })]
    [InlineData(PaginationFilterOperator.In, "[0, 2]", new[] { 1, 3 })]
    [InlineData(PaginationFilterOperator.In, "[0, \"Disabled\"]", new[] { 1, 3 })]
    public void ApplyToWithoutPaging_JsonNumericEnumValues_ReturnsMatchingResults(PaginationFilterOperator filterOperator, string json, int[] expectedIds)
    {
        // Arrange
        using var document = JsonDocument.Parse(json);

        // Act
        var result = CustomerPaginationTestData.ApplyFilter("status", filterOperator, document.RootElement);

        // Assert
        Assert.Equal(expectedIds, result);
    }

    [Fact]
    public void ApplyToWithoutPaging_InFilter_UsesEnumerableContains()
    {
        // Arrange
        var request = new PaginationRequest
        {
            Filters = [new FilterDescriptor { Field = "displayName", Operator = PaginationFilterOperator.In, Value = new[] { "Ben" } }]
        };

        // Act
        var query = CustomerPagination.ApplyToWithoutPaging(CustomerPaginationTestData.CreateCustomers(), request);

        // Assert
        var where = Assert.IsAssignableFrom<MethodCallExpression>(query.Expression);
        var quote = Assert.IsType<UnaryExpression>(where.Arguments[1]);
        var predicate = Assert.IsAssignableFrom<LambdaExpression>(quote.Operand);
        var contains = Assert.IsAssignableFrom<MethodCallExpression>(predicate.Body);
        Assert.Equal(typeof(Enumerable), contains.Method.DeclaringType);
    }
}


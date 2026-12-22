using System.Text.Json;
using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(CustomerPagination))]
[TestSubject(typeof(KeysetPagedResult<>))]
public sealed class KeysetPaginationTests
{
    [Fact]
    public void ToKeysetPagedResult_NoCursor_ReturnsFirstPageAndNextCursor()
    {
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        };

        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal(2, result.PageSize);
        Assert.Equal([3, 2], result.Items.Select(customer => customer.Id));
        Assert.True(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
        Assert.NotNull(result.Next);
        Assert.Contains(result.Next.Values, value => value is { Field: "years", Value: 32 });
        Assert.NotNull(result.Previous);
        Assert.Contains(result.Previous.Values, value => value is { Field: "years", Value: 25 });
    }

    [Fact]
    public void ToKeysetPagedResult_AfterCursor_ReturnsNextPage()
    {
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            After = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "years", Value = 32 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        };

        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal([4, 1], result.Items.Select(customer => customer.Id));
        Assert.False(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
        Assert.Contains(result.Next!.Values, value => value is { Field: "years", Value: 41 });
    }

    [Fact]
    public void ToKeysetPagedResult_DescendingAfterCursor_ReturnsNextPage()
    {
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            After = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "years", Value = 36 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "years", Descending = true }
            ]
        };

        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal([2, 3], result.Items.Select(customer => customer.Id));
        Assert.False(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
    }

    [Fact]
    public void ToKeysetPagedResult_BeforeCursor_ReturnsPreviousPage()
    {
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            Before = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "years", Value = 36 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        };

        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal([3, 2], result.Items.Select(customer => customer.Id));
        Assert.True(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public void ToKeysetPagedResult_CompositeCursor_ReturnsNextPage()
    {
        var firstPage = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 2,
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id" }
            ]
        });

        Assert.Equal([3, 1], firstPage.Items.Select(customer => customer.Id));
        Assert.NotNull(firstPage.Next);
        Assert.Equal(["city", "id"], firstPage.Next.Values.Select(value => value.Field));
        Assert.Equal(["Bern", 1], firstPage.Next.Values.Select(value => value.Value));

        var secondPage = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 2,
            After = firstPage.Next,
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id" }
            ]
        });

        Assert.Equal([2, 4], secondPage.Items.Select(customer => customer.Id));
        Assert.False(secondPage.HasNextPage);
    }

    [Fact]
    public void ToKeysetPagedResult_CompositeCursorWithMixedDirections_ReturnsNextPage()
    {
        var firstPage = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 2,
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id", Descending = true }
            ]
        });

        Assert.Equal([3, 1], firstPage.Items.Select(customer => customer.Id));

        var secondPage = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 2,
            After = firstPage.Next,
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id", Descending = true }
            ]
        });

        Assert.Equal([4, 2], secondPage.Items.Select(customer => customer.Id));
    }

    [Fact]
    public void ToKeysetPagedResult_InvalidPageSize_NormalizesPageSize()
    {
        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 0,
            Sorts =
            [
                new SortDescriptor { Field = "id" }
            ]
        });

        Assert.Equal(1, result.PageSize);
        Assert.Single(result.Items);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public void ToKeysetPagedResult_JsonCursorValues_ConvertsToSortMemberTypes()
    {
        var request = JsonSerializer.Deserialize<KeysetPaginationRequest>(
            """
            {
              "pageSize": 2,
              "after": {
                "values": [
                  {
                    "field": "created",
                    "value": "2024-01-25T08:00:00Z"
                  }
                ]
              },
              "sorts": [
                {
                  "field": "created"
                }
              ]
            }
            """,
            CustomerPaginationTestData.HttpJsonOptions)!;

        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal([2, 3], result.Items.Select(customer => customer.Id));
    }

    [Fact]
    public void ToKeysetPagedResult_EmptyPage_ReturnsNoCursors()
    {
        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), new KeysetPaginationRequest
        {
            PageSize = 2,
            After = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "id", Value = 4 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "id" }
            ]
        });

        Assert.Empty(result.Items);
        Assert.Null(result.Next);
        Assert.Null(result.Previous);
        Assert.False(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
    }

    [Theory]
    [InlineData(false, new[] { 2, 3 })]
    [InlineData(true, new[] { 3, 2 })]
    public void ToKeysetPagedResult_BeforeCursorWithMultiplePrecedingPages_ReturnsImmediatelyPrecedingPage(bool descending, int[] expectedIds)
    {
        // Arrange
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            Before = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "id", Value = descending ? 1 : 4 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "id", Descending = descending }
            ]
        };

        // Act
        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        // Assert
        Assert.Equal(expectedIds, result.Items.Select(customer => customer.Id));
        Assert.True(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
        Assert.Equal(expectedIds[0], Assert.Single(result.Previous!.Values).Value);
        Assert.Equal(expectedIds[1], Assert.Single(result.Next!.Values).Value);
    }

    [Fact]
    public void ToKeysetPagedResult_CompositeBeforeCursorWithMixedDirections_ReturnsImmediatelyPrecedingPage()
    {
        // Arrange
        var request = new KeysetPaginationRequest
        {
            PageSize = 2,
            Before = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "city", Value = "Zurich" },
                    new KeysetCursorValue { Field = "id", Value = 2 }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id", Descending = true }
            ]
        };

        // Act
        var result = CustomerPagination.ToKeysetPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        // Assert
        Assert.Equal([1, 4], result.Items.Select(customer => customer.Id));
        Assert.True(result.HasPreviousPage);
    }
}


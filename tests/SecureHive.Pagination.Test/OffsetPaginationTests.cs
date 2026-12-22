using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(CustomerPagination))]
[TestSubject(typeof(PagedResult<>))]
public sealed class OffsetPaginationTests
{
    [Fact]
    public void ApplyTo_ConfiguredFilterSortAndPage_ReturnsMappedResults()
    {
        var request = new PaginationRequest
        {
            Page = 1,
            PageSize = 2,
            Filters =
            [
                new FilterDescriptor { Field = "displayName", Operator = PaginationFilterOperator.StartsWith, Value = "An" }
            ],
            Sorts =
            [
                new SortDescriptor { Field = "years", Descending = true }
            ]
        };

        var result = CustomerPagination.ApplyTo(CustomerPaginationTestData.CreateCustomers(), request).ToArray();

        Assert.Equal([1, 4], result.Select(customer => customer.Id));
    }

    [Fact]
    public void ApplyToWithoutPaging_MultipleSortFieldsAndDirections_ReturnsOrderedResults()
    {
        var request = new PaginationRequest
        {
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "years", Descending = true }
            ]
        };

        var result = CustomerPaginationTestData.CreateCustomers().ApplyRequest(request);

        Assert.Equal([3, 1, 4, 2], result);
    }

    [Fact]
    public void ApplyTo_InvalidPageValues_NormalizesAndReturnsPagedResults()
    {
        var request = new PaginationRequest
        {
            Page = 0,
            PageSize = 0,
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        };

        var result = CustomerPagination.ApplyTo(CustomerPaginationTestData.CreateCustomers(), request).ToArray();

        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    [Fact]
    public void ToPagedResult_ValidRequest_ReturnsItemsTotalCountAndPageMetadata()
    {
        var request = new PaginationRequest
        {
            Page = 2,
            PageSize = 2,
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        };

        var result = CustomerPagination.ToPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal([4, 1], result.Items.Select(customer => customer.Id));
    }

    [Fact]
    public void ToPagedResult_PageAfterLastResult_ReturnsEmptyItems()
    {
        var request = new PaginationRequest
        {
            Page = 10,
            PageSize = 2,
            Sorts =
            [
                new SortDescriptor { Field = "id" }
            ]
        };

        var result = CustomerPagination.ToPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        Assert.Empty(result.Items);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Theory]
    [InlineData(int.MaxValue, 2)]
    [InlineData(int.MaxValue, int.MaxValue)]
    [InlineData(65537, 65536)]
    public void ApplyTo_OffsetExceedsIntRange_ReturnsEmptyItems(int page, int pageSize)
    {
        // Arrange
        var request = new PaginationRequest { Page = page, PageSize = pageSize };

        // Act
        var result = CustomerPagination.ApplyTo(CustomerPaginationTestData.CreateCustomers(), request).ToArray();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void ToPagedResult_OffsetExceedsIntRange_ReturnsEmptyItemsAndTotalCount()
    {
        // Arrange
        var request = new PaginationRequest { Page = int.MaxValue, PageSize = 2 };

        // Act
        var result = CustomerPagination.ToPagedResult(CustomerPaginationTestData.CreateCustomers(), request);

        // Assert
        Assert.Empty(result.Items);
        Assert.Equal(int.MaxValue, result.Page);
        Assert.Equal(4, result.TotalCount);
    }
}


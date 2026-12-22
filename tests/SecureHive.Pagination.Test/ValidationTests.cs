using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(CustomerPagination))]
[TestSubject(typeof(PaginationConfigurationException))]
public sealed class ValidationTests
{
    [Fact]
    public void Validate_ConfiguredAndUnconfiguredGroups_AllowsConfiguredAndRejectsUnconfigured()
    {
        CustomerPagination.Validate(new PaginationRequest
        {
            Groups =
            [
                new GroupDescriptor { Field = "city" }
            ]
        });

        var exception = Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new PaginationRequest
        {
            Groups =
            [
                new GroupDescriptor { Field = "displayName" }
            ]
        }));

        Assert.Contains("Grouping", exception.Message);
        Assert.Contains("displayName", exception.Message);
    }

    [Fact]
    public void Validate_UnconfiguredFieldsAndOperators_ThrowsPaginationConfigurationException()
    {
        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor { Field = "unknown", Operator = PaginationFilterOperator.Equals, Value = "x" }
            ]
        }));

        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor { Field = "years", Operator = PaginationFilterOperator.Contains, Value = "3" }
            ]
        }));

        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new PaginationRequest
        {
            Sorts =
            [
                new SortDescriptor { Field = "active" }
            ]
        }));
    }

    [Fact]
    public void Validate_KeysetMissingSortsAndInvalidCursors_ThrowsPaginationConfigurationException()
    {
        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new KeysetPaginationRequest()));

        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new KeysetPaginationRequest
        {
            After = new KeysetCursor(),
            Before = new KeysetCursor(),
            Sorts =
            [
                new SortDescriptor { Field = "years" }
            ]
        }));

        Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new KeysetPaginationRequest
        {
            After = new KeysetCursor
            {
                Values =
                [
                    new KeysetCursorValue { Field = "city", Value = "Bern" }
                ]
            },
            Sorts =
            [
                new SortDescriptor { Field = "city" },
                new SortDescriptor { Field = "id" }
            ]
        }));
    }

    [Fact]
    public void Validate_KeysetUnconfiguredGrouping_ThrowsPaginationConfigurationException()
    {
        var exception = Assert.Throws<PaginationConfigurationException>(() => CustomerPagination.Validate(new KeysetPaginationRequest
        {
            Sorts =
            [
                new SortDescriptor { Field = "id" }
            ],
            Groups =
            [
                new GroupDescriptor { Field = "displayName" }
            ]
        }));

        Assert.Contains("Grouping", exception.Message);
        Assert.Contains("displayName", exception.Message);
    }
}


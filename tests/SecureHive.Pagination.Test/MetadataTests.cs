using SecureHive.Pagination;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(CustomerPagination))]
[TestSubject(typeof(PaginationFieldDefinition))]
public sealed class MetadataTests
{
    [Fact]
    public void GetFields_ConfiguredProfile_ReturnsFieldMetadata()
    {
        var fields = CustomerPagination.GetFields();

        Assert.Contains(fields, field => field is { InputName: "city", EntityPath: "Address.City", Group: true, Sort: true });
        Assert.Contains(fields, field => field is { InputName: "displayName", EntityPath: "Name", Sort: true });
        Assert.Contains(fields, field => field.InputName == "active" && field.Filters == PaginationFilterOperations.Equals);
    }
}

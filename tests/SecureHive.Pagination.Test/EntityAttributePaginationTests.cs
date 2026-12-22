using System.Text.Json;
using System.Text.Json.Serialization;

namespace SecureHive.Pagination.Test;

[TestSubject(typeof(AttributeCustomer))]
[TestSubject(typeof(PaginationProfileAttribute))]
[TestSubject(typeof(PaginationFieldAttribute))]
public sealed class EntityAttributePaginationTests
{
    [Fact]
    public void ApplyToWithoutPaging_EntityPropertyAttributes_ReturnsFilteredResults()
    {
        var request = new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor
                {
                    Field = nameof(AttributeCustomer.Id),
                    Operator = PaginationFilterOperator.Equals,
                    Value = 2
                }
            ]
        };

        var result = AttributeCustomer.ApplyToWithoutPaging(CreateCustomers(), request).Select(customer => customer.Id).ToArray();

        Assert.Equal([2], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_NestedTypePropertyAttribute_ReturnsFilteredResults()
    {
        var request = new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor
                {
                    Field = AttributeCustomerFields.City,
                    Operator = PaginationFilterOperator.Equals,
                    Value = "Bern"
                }
            ],
            Sorts =
            [
                new SortDescriptor { Field = nameof(AttributeCustomer.Id) }
            ]
        };

        var result = AttributeCustomer.ApplyToWithoutPaging(CreateCustomers(), request).Select(customer => customer.Id).ToArray();

        Assert.Equal([1, 3], result);
    }

    [Fact]
    public void ApplyToWithoutPaging_PropertyAttributeNestedPath_ReturnsFilteredResults()
    {
        var request = new PaginationRequest
        {
            Filters =
            [
                new FilterDescriptor
                {
                    Field = AttributeCustomerFields.Country,
                    Operator = PaginationFilterOperator.Equals,
                    Value = "CH"
                }
            ],
            Sorts =
            [
                new SortDescriptor { Field = nameof(AttributeCustomer.Id) }
            ]
        };

        var result = AttributeCustomer.ApplyToWithoutPaging(CreateCustomers(), request).Select(customer => customer.Id).ToArray();

        Assert.Equal([1, 2, 3], result);
    }

    [Fact]
    public void GetFields_EntityLevelProfile_ReturnsPropertyMetadata()
    {
        var fields = AttributeCustomer.GetFields();

        Assert.Contains(fields, field => field is { InputName: nameof(AttributeCustomer.Id), EntityPath: nameof(AttributeCustomer.Id), Sort: true });
        Assert.Contains(fields, field => field is { InputName: AttributeCustomerFields.DisplayName, EntityPath: nameof(AttributeCustomer.Name), Sort: true });
        Assert.Contains(fields, field => field is { InputName: AttributeCustomerFields.City, EntityPath: "Address.City", Group: true });
        Assert.Contains(fields, field => field is { InputName: AttributeCustomerFields.Country, EntityPath: "Address.Country" });
    }

    [Fact]
    public void Serialize_EntityLevelProfile_ReturnsJsonWithoutPaginationMembers()
    {
        var json = JsonSerializer.Serialize(CreateCustomers().First());

        Assert.Contains("\"fullName\":\"Ana\"", json);
        Assert.DoesNotContain("Fields", json);
        Assert.DoesNotContain("FieldMap", json);
        Assert.DoesNotContain("Pagination", json);
    }

    private static IQueryable<AttributeCustomer> CreateCustomers()
    {
        return new[]
        {
            new AttributeCustomer
            {
                Id = 1,
                Name = "Ana",
                Age = 41,
                Address = new AttributeCustomerAddress { City = "Bern", Country = "CH" }
            },
            new AttributeCustomer
            {
                Id = 2,
                Name = "Ben",
                Age = 32,
                Address = new AttributeCustomerAddress { City = "Zurich", Country = "CH" }
            },
            new AttributeCustomer
            {
                Id = 3,
                Name = "Ann",
                Age = 25,
                Address = new AttributeCustomerAddress { City = "Bern", Country = "CH" }
            },
            new AttributeCustomer
            {
                Id = 4,
                Name = "Beth",
                Age = 29,
                Address = new AttributeCustomerAddress { City = "Berlin", Country = "DE" }
            }
        }.AsQueryable();
    }
}

internal static class AttributeCustomerFields
{
    public const string DisplayName = "displayName";
    public const string City = "city";
    public const string Country = "country";
}

[PaginationProfile]
internal sealed partial class AttributeCustomer
{
    [PaginationField(Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
    public int Id { get; init; }

    [JsonPropertyName("fullName")]
    [PaginationField(AttributeCustomerFields.DisplayName, Filters = PaginationFilterOperations.StartsWith | PaginationFilterOperations.Equals, Sort = true)]
    public string Name { get; init; } = string.Empty;

    [PaginationField(Filters = PaginationFilterOperations.GreaterThanOrEqual, Sort = true)]
    public int Age { get; init; }

    [PaginationField(AttributeCustomerFields.Country, nameof(AttributeCustomerAddress.Country), Filters = PaginationFilterOperations.Equals)]
    public AttributeCustomerAddress Address { get; init; } = new();
}

internal sealed class AttributeCustomerAddress
{
    [PaginationField(AttributeCustomerFields.City, Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
    public string City { get; init; } = string.Empty;

    public string Country { get; init; } = string.Empty;
}

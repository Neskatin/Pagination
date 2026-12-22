using SecureHive.Pagination;

namespace SecureHive.Pagination.SampleApi;

[PaginationProfile(typeof(Customer))]
[PaginationField("id", "Id", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true)]
[PaginationField(
    "name",
    "Name",
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.NotEquals |
              PaginationFilterOperations.Contains |
              PaginationFilterOperations.StartsWith |
              PaginationFilterOperations.EndsWith |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField(
    "age",
    "Age",
    Filters = PaginationFilterOperations.Equals |
              PaginationFilterOperations.GreaterThan |
              PaginationFilterOperations.GreaterThanOrEqual |
              PaginationFilterOperations.LessThan |
              PaginationFilterOperations.LessThanOrEqual |
              PaginationFilterOperations.In,
    Sort = true)]
[PaginationField("city", "City", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Sort = true, Group = true)]
[PaginationField("externalId", "ExternalId", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In)]
[PaginationField("active", "IsActive", Filters = PaginationFilterOperations.Equals)]
[PaginationField("balance", "Balance", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.GreaterThanOrEqual, Sort = true)]
[PaginationField("created", "CreatedAt", Filters = PaginationFilterOperations.LessThan | PaginationFilterOperations.GreaterThanOrEqual, Sort = true)]
[PaginationField("status", "Status", Filters = PaginationFilterOperations.Equals | PaginationFilterOperations.In, Group = true)]
public static partial class CustomerPagination;


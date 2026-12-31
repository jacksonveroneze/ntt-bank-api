using JacksonVeroneze.NET.Pagination.Enums;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetAccountsPagedRestRequest(
    int CustomerId,
    int? Page = null,
    int? PageSize = null,
    string? OrderBy = null,
    SortDirection? Order = null);

using JacksonVeroneze.NET.Pagination.Enums;

namespace NttBankApi.Api.Endpoints.Accounts.v1.Models;

public sealed record GetAccountsPagedRestRequest(
    int? Page = null,
    int? PageSize = null,
    string? OrderBy = null,
    SortDirection? Order = null,
    string? CustomerId = null,
    string? AccountType = null);

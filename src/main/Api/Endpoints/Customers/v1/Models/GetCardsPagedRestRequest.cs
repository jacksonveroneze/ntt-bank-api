using JacksonVeroneze.NET.Pagination.Enums;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetCardsPagedRestRequest(
    string CustomerId,
    int? Page = null,
    int? PageSize = null,
    string? OrderBy = null,
    SortDirection? Order = null);

using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Domain.Enums;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetCustomersPagedRestRequest(
    int? Page = null,
    int? PageSize = null,
    string? OrderBy = null,
    SortDirection? Order = null,
    Gender? Gender = null,
    CustomerStatus? Status = null);

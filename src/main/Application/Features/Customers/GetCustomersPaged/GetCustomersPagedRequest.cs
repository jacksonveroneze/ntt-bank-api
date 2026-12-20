using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Abstractions.UseCases;
using NttBankApi.Application.Common.Models.Request;
using NttBankApi.Application.Features.Customers.Common.Models;
using NttBankApi.Domain.Enums;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed record GetCustomersPagedRequest()
    : PagedRequest(DefaultOrderBy, DefaultOrder),
        IBaseRequest
{
    private const string DefaultOrderBy = nameof(CustomerResponse.Id);

    private const SortDirection DefaultOrder = SortDirection.Ascending;

    public Gender? Gender { get; init; }

    public CustomerStatus? Status { get; init; }
}

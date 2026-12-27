using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Abstractions.UseCases;
using NttBankApi.Application.Common.Models.Request;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public sealed record GetAccountsPagedRequest()
    : PagedRequest(DefaultOrderBy, DefaultOrder),
        IBaseRequest
{
    private const string DefaultOrderBy = nameof(AccountResponse.Id);

    private const SortDirection DefaultOrder = SortDirection.Ascending;

    public string? CustomerId { get; init; }

    public string? AccountType { get; init; }
}

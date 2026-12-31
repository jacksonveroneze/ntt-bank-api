using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Abstractions.UseCases;
using NttBankApi.Application.Common.Models.Request;
using NttBankApi.Application.Features.Transactions.Common.Models;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public sealed record GetTransactionsPagedRequest()
    : PagedRequest(DefaultOrderBy, DefaultOrder),
        IBaseRequest
{
    private const string DefaultOrderBy = nameof(AccountTransactionsResponse.TxnDate);

    private const SortDirection DefaultOrder = SortDirection.Descending;

    public int AccountId { get; init; }

    public DateOnly? FromDate { get; init; }

    public DateOnly? ToDate { get; init; }
}

using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Transactions.Common.Models;

namespace NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;

public sealed record GetCardTransactionsPagedResponse
    : PagedResponse<List<CardTransactionsResponse>>;

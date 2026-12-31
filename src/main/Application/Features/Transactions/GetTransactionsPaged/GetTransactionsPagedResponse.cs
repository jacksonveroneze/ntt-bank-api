using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Transactions.Common.Models;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public sealed record GetTransactionsPagedResponse
    : PagedResponse<List<AccountTransactionsResponse>>;

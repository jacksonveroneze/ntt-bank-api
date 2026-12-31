using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;

public sealed record GetAccountTransactionsPagedResponse
    : PagedResponse<List<AccountTransactionsResponse>>;

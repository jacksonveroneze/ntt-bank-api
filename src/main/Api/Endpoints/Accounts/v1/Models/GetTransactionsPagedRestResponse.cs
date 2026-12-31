using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Transactions.Common.Models;

namespace NttBankApi.Api.Endpoints.Accounts.v1.Models;

public sealed record GetTransactionsPagedRestResponse
    : PagedResponse<List<AccountTransactionsResponse>>;

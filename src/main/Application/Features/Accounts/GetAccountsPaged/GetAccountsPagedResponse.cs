using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public sealed record GetAccountsPagedResponse
    : PagedResponse<List<AccountResponse>>;

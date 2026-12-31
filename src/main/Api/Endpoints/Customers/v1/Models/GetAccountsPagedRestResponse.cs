using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetAccountsPagedRestResponse
    : PagedResponse<List<AccountResponse>>;

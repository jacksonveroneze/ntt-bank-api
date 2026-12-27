using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public sealed record GetAccountByIdResponse
    : DataResponse<AccountResponse>;

using Microsoft.AspNetCore.Mvc;

namespace NttBankApi.Api.Endpoints.Accounts.v1.Models;

public sealed record GetAccountTransactionsPagedRestRequest(
    int AccountId,
    [FromQuery(Name = "from")] DateOnly? FromDate = null,
    [FromQuery(Name = "to")] DateOnly? ToDate = null,
    int? Page = null,
    int? PageSize = null);

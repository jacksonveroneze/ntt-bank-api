using Microsoft.AspNetCore.Mvc;

namespace NttBankApi.Api.Endpoints.Cards.v1.Models;

public sealed record GetCardTransactionsPagedRestRequest(
    int CardId,
    [FromQuery(Name = "from")] DateOnly? FromDate = null,
    [FromQuery(Name = "to")] DateOnly? ToDate = null,
    int? Page = null,
    int? PageSize = null);

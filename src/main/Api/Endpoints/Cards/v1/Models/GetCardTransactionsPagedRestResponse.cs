using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Transactions.Common.Models;

namespace NttBankApi.Api.Endpoints.Cards.v1.Models;

public sealed record GetCardTransactionsPagedRestResponse
    : PagedResponse<List<CardTransactionsResponse>>;

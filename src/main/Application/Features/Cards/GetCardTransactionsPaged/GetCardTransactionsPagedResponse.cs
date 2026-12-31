using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Cards.Common.Models;

namespace NttBankApi.Application.Features.Cards.GetCardTransactionsPaged;

public sealed record GetCardTransactionsPagedResponse
    : PagedResponse<List<CardTransactionsResponse>>;

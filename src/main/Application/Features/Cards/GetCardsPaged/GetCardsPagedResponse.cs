using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Cards.Common.Models;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public sealed record GetCardsPagedResponse
    : PagedResponse<List<CardResponse>>;

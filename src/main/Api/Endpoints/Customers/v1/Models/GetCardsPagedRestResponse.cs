using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Cards.Common.Models;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed record GetCardsPagedRestResponse
    : PagedResponse<List<CardResponse>>;

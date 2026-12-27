using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Abstractions.UseCases;
using NttBankApi.Application.Common.Models.Request;
using NttBankApi.Application.Features.Cards.Common.Models;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public sealed record GetCardsPagedRequest()
    : PagedRequest(DefaultOrderBy, DefaultOrder),
        IBaseRequest
{
    private const string DefaultOrderBy = nameof(CardResponse.Id);

    private const SortDirection DefaultOrder = SortDirection.Ascending;

    public string CustomerId { get; init; } = string.Empty;
}

using FluentValidation;
using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Features.Cards.Common.Models;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public sealed class GetCardsPagedValidator : AbstractValidator<GetCardsPagedRequest>
{
    private const int MaxPageSize = 100;

    private const int CustomerIdMaxLength = 20;

    private static readonly string[] AllowedOrderBy =
    [
        nameof(CardResponse.Id),
    ];

    public GetCardsPagedValidator()
    {
        RuleFor(request => request.CustomerId)
            .NotEmpty()
            .MaximumLength(CustomerIdMaxLength);

        RuleFor(request => request.Page)
            .NotNull()
            .GreaterThanOrEqualTo(1);

        RuleFor(request => request.PageSize)
            .NotNull()
            .InclusiveBetween(1, MaxPageSize);

        RuleFor(request => request.OrderBy)
            .Must(orderBy => AllowedOrderBy.Contains(
                orderBy, StringComparer.OrdinalIgnoreCase));

        // a lib de paginação só ordena crescente
        RuleFor(request => request.Order)
            .Equal(SortDirection.Ascending);
    }
}

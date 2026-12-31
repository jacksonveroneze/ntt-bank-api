using FluentValidation;
using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Features.Accounts.Common.Models;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public sealed class GetAccountsPagedValidator : AbstractValidator<GetAccountsPagedRequest>
{
    private const int MaxPageSize = 100;

    private static readonly string[] AllowedOrderBy =
    [
        nameof(AccountResponse.Id),
    ];

    public GetAccountsPagedValidator()
    {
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

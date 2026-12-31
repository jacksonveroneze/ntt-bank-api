using FluentValidation;
using JacksonVeroneze.NET.Pagination.Enums;
using NttBankApi.Application.Features.Customers.Common.Models;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedValidator : AbstractValidator<GetCustomersPagedRequest>
{
    private const int MaxPageSize = 100;

    private static readonly string[] AllowedOrderBy =
    [
        nameof(CustomerResponse.Id),
    ];

    public GetCustomersPagedValidator()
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

        RuleFor(request => request.Gender)
            .IsInEnum();
    }
}

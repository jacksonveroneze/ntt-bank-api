using FluentValidation;
using NttBankApi.Application.Features.Customers.Common.Models;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedValidator : AbstractValidator<GetCustomersPagedRequest>
{
    private const int MaxPageSize = 100;

    private static readonly string[] AllowedOrderBy =
    [
        nameof(CustomerResponse.Id),
        nameof(CustomerResponse.Name),
        nameof(CustomerResponse.CreatedAt),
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

        RuleFor(request => request.Order)
            .IsInEnum();

        RuleFor(request => request.Gender)
            .IsInEnum();

        RuleFor(request => request.Status)
            .IsInEnum();
    }
}

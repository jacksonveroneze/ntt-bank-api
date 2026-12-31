using FluentValidation;

namespace NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;

public sealed class GetCardTransactionsPagedValidator
    : AbstractValidator<GetCardTransactionsPagedRequest>
{
    private const int MaxPageSize = 100;

    public GetCardTransactionsPagedValidator()
    {
        RuleFor(request => request.Page)
            .NotNull()
            .GreaterThanOrEqualTo(1);

        RuleFor(request => request.PageSize)
            .NotNull()
            .InclusiveBetween(1, MaxPageSize);

        RuleFor(request => request.ToDate)
            .GreaterThanOrEqualTo(request => request.FromDate)
            .When(request => request.FromDate.HasValue && request.ToDate.HasValue);
    }
}

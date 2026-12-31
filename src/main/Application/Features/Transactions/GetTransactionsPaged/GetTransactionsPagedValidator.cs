using FluentValidation;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public sealed class GetTransactionsPagedValidator
    : AbstractValidator<GetTransactionsPagedRequest>
{
    private const int MaxPageSize = 100;

    public GetTransactionsPagedValidator()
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

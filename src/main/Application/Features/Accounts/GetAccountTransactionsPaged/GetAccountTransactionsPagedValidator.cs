using FluentValidation;

namespace NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;

public sealed class GetAccountTransactionsPagedValidator
    : AbstractValidator<GetAccountTransactionsPagedRequest>
{
    private const int MaxPageSize = 100;

    public GetAccountTransactionsPagedValidator()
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

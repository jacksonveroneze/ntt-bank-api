using System.Linq.Expressions;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Infrastructure.Builders.Filters;

public sealed class AccountPagedFilterBuilder(
    AccountPagedFilter filter)
{
    public static AccountPagedFilterBuilder Create(
        AccountPagedFilter filter)
    {
        return new AccountPagedFilterBuilder(filter);
    }

    public Expression<Func<Account, bool>> Build()
    {
        FilterBuilder<Account> builder = new();

        if (!string.IsNullOrWhiteSpace(filter.CustomerId))
        {
            builder.And(account => account.CustomerId == filter.CustomerId);
        }

        if (!string.IsNullOrWhiteSpace(filter.AccountType))
        {
            builder.And(account => account.AccountType == filter.AccountType);
        }

        return builder.Build();
    }
}

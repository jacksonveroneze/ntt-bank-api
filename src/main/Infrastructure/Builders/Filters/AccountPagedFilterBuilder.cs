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

        // sempre aplicado: a consulta nunca pode ficar sem o cliente
        builder.And(account => account.CustomerId == filter.CustomerId);

        return builder.Build();
    }
}

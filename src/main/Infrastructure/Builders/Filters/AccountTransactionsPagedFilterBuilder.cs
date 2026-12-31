using System.Linq.Expressions;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Infrastructure.Builders.Filters;

public sealed class AccountTransactionsPagedFilterBuilder(
    AccountTransactionsPagedFilter filter)
{
    public static AccountTransactionsPagedFilterBuilder Create(
        AccountTransactionsPagedFilter filter)
    {
        return new AccountTransactionsPagedFilterBuilder(filter);
    }

    public Expression<Func<AccountTransactions, bool>> Build()
    {
        FilterBuilder<AccountTransactions> builder = new();

        // sempre aplicado: a consulta nunca pode ficar sem a conta
        builder.And(transaction => transaction.AccountId == filter.AccountId);

        if (filter.FromDate.HasValue)
        {
            builder.And(transaction => transaction.TxnDate >= filter.FromDate);
        }

        if (filter.ToDate.HasValue)
        {
            builder.And(transaction => transaction.TxnDate <= filter.ToDate);
        }

        return builder.Build();
    }
}

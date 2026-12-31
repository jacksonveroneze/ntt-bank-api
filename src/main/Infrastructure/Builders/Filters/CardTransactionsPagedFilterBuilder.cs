using System.Linq.Expressions;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Infrastructure.Builders.Filters;

public sealed class CardTransactionsPagedFilterBuilder(
    CardTransactionsPagedFilter filter)
{
    public static CardTransactionsPagedFilterBuilder Create(
        CardTransactionsPagedFilter filter)
    {
        return new CardTransactionsPagedFilterBuilder(filter);
    }

    public Expression<Func<CardTransactions, bool>> Build()
    {
        FilterBuilder<CardTransactions> builder = new();

        // sempre aplicado: a consulta nunca pode ficar sem o cartão
        builder.And(transaction => transaction.CardId == filter.CardId);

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

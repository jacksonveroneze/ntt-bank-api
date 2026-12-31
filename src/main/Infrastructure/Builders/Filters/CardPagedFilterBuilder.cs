using System.Linq.Expressions;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Infrastructure.Builders.Filters;

public sealed class CardPagedFilterBuilder(
    CardPagedFilter filter)
{
    public static CardPagedFilterBuilder Create(
        CardPagedFilter filter)
    {
        return new CardPagedFilterBuilder(filter);
    }

    public Expression<Func<Card, bool>> Build()
    {
        FilterBuilder<Card> builder = new();

        // sempre aplicado: a consulta nunca pode ficar sem o cliente
        builder.And(card => card.CustomerId == filter.CustomerId);

        return builder.Build();
    }
}

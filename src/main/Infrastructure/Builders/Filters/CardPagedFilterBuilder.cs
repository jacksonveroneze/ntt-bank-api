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

        // sempre aplicado: cliente sem conta não pode virar "sem filtro"
        IReadOnlyCollection<string> accountIds = filter.AccountIds ?? [];

        builder.And(card => card.AccountId != null
            && accountIds.Contains(card.AccountId));

        return builder.Build();
    }
}

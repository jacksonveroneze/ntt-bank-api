using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Application.Abstractions.Repositories.Cards;

public interface ICardTransactionsRepository
{
    Task<Page<CardTransactions>> GetPagedAsync(
        CardTransactionsPagedFilter filter,
        CancellationToken cancellationToken);
}

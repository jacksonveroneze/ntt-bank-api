using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Cards;

public sealed class CardTransactionsRepository(
    IEfCoreRepository<CardTransactions, DefaultDbContext> efRepository)
    : ICardTransactionsRepository
{
    public Task<Page<CardTransactions>> GetPagedAsync(
        CardTransactionsPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        Expression<Func<CardTransactions, bool>> expression =
            CardTransactionsPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            filter.Pagination!,
            expression,
            account => account.TxnDate,
            cancellationToken);
    }
}

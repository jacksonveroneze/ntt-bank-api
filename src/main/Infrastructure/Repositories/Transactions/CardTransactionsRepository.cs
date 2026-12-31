using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Abstractions.Repositories.Transactions;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Transactions;

public sealed class CardTransactionsRepository(
    IEfCoreRepository<CardTransactions, DefaultDbContext> efRepository)
    : ICardTransactionsRepository
{
    public async Task<Page<CardTransactions>> GetPagedAsync(
        CardTransactionsPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        PaginationParameters pagination = filter.Pagination
            ?? throw new ArgumentException(
                "Pagination is required.", nameof(filter));

        Expression<Func<CardTransactions, bool>> expression =
            CardTransactionsPagedFilterBuilder.Create(filter).Build();

        // consulta própria: a paginação da lib só ordena crescente, por um campo
        IQueryable<CardTransactions> transactions = efRepository.DbSet;

        IQueryable<CardTransactions> query = transactions.Where(expression);

        int total = await query.CountAsync(cancellationToken);

        // página muito alta não pode estourar o int e virar deslocamento negativo
        long offset = (pagination.Page - 1L) * pagination.PageSize;

        List<CardTransactions> data = await query
            // sem data por último; o PostgreSQL poria os nulos no topo
            .OrderByDescending(transaction => transaction.TxnDate.HasValue)
            .ThenByDescending(transaction => transaction.TxnDate)
            .ThenByDescending(transaction => transaction.Id)
            .Skip((int)Math.Min(offset, int.MaxValue))
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        PageInfo pageInfo = new(
            pagination.Page, pagination.PageSize, total);

        return new Page<CardTransactions>(data, pageInfo);
    }
}

using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Application.Abstractions.Repositories.Transactions;

public interface ICardTransactionsRepository
{
    Task<Page<CardTransactions>> GetPagedAsync(
        CardTransactionsPagedFilter filter,
        CancellationToken cancellationToken);
}

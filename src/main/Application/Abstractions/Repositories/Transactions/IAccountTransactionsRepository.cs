using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Application.Abstractions.Repositories.Transactions;

public interface IAccountTransactionsRepository
{
    Task<Page<AccountTransactions>> GetPagedAsync(
        AccountTransactionsPagedFilter filter,
        CancellationToken cancellationToken);
}

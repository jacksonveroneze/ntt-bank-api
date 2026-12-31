using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Application.Abstractions.Repositories.Accounts;

public interface IAccountTransactionsRepository
{
    Task<Page<AccountTransactions>> GetPagedAsync(
        AccountTransactionsPagedFilter filter,
        CancellationToken cancellationToken);
}

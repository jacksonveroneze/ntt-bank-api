using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Accounts;

public sealed class AccountTransactionsRepository(
    IEfCoreRepository<AccountTransactions, DefaultDbContext> efRepository)
    : IAccountTransactionsRepository
{
    public Task<Page<AccountTransactions>> GetPagedAsync(
        AccountTransactionsPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        Expression<Func<AccountTransactions, bool>> expression =
            AccountTransactionsPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            filter.Pagination!,
            expression,
            account => account.TxnDate,
            cancellationToken);
    }
}

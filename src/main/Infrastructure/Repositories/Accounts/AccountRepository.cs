using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Accounts;

public sealed class AccountRepository(
    IEfCoreRepository<Account, DefaultDbContext> efRepository) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        return efRepository.GetByIdAsync(
            filter => filter.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetIdsByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken)
    {
        var accounts = await efRepository.GetAllAsync(
            account => account.CustomerId == customerId, cancellationToken);

        return accounts
            .Select(account => account.Id)
            .ToArray();
    }

    public Task<Page<Account>> GetPagedAsync(
        AccountPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        Expression<Func<Account, bool>> expression =
            AccountPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            filter.Pagination!,
            expression,
            account => account.Id,
            cancellationToken);
    }
}

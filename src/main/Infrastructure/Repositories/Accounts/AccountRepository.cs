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

    public Task<Page<Account>> GetPagedAsync(
        AccountPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        PaginationParameters pagination = filter.Pagination
            ?? throw new ArgumentException(
                "Pagination is required.", nameof(filter));

        Expression<Func<Account, bool>> expression =
            AccountPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            pagination,
            expression,
            account => account.Id,
            cancellationToken);
    }
}

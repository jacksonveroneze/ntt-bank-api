using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Application.Abstractions.Repositories.Accounts;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<int>> GetIdsByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken);

    Task<Page<Account>> GetPagedAsync(
        AccountPagedFilter filter,
        CancellationToken cancellationToken);
}

using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Accounts.Common.Filters;
using NttBankApi.Domain.Accounts;

namespace NttBankApi.Application.Abstractions.Repositories.Accounts;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetIdsByCustomerIdAsync(
        string customerId,
        CancellationToken cancellationToken);

    Task<Page<Account>> GetPagedAsync(
        AccountPagedFilter filter,
        CancellationToken cancellationToken);
}

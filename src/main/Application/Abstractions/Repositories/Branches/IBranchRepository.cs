using NttBankApi.Domain.Branches;

namespace NttBankApi.Application.Abstractions.Repositories.Branches;

public interface IBranchRepository
{
    Task<Branch?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);
}

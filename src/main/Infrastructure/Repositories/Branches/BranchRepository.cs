using JacksonVeroneze.NET.EntityFramework.Interfaces;
using NttBankApi.Application.Abstractions.Repositories.Branches;
using NttBankApi.Domain.Branches;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Branches;

public sealed class BranchRepository(
    IEfCoreRepository<Branch, DefaultDbContext> efRepository) 
    : IBranchRepository
{
    public Task<Branch?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return efRepository.GetByIdAsync(
            filter => filter.Id == id, cancellationToken);
    }
}

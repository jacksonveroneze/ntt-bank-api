using JacksonVeroneze.NET.EntityFramework.Interfaces;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Domain.Customers;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Customers;

public sealed class CustomerRepository(
    IEfCoreRepository<Customer, DefaultDbContext> efRepository) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return efRepository.GetByIdAsync(
            filter => filter.Id == id, cancellationToken);
    }
}

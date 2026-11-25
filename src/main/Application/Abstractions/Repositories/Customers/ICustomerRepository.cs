using NttBankApi.Domain.Customers;

namespace NttBankApi.Application.Abstractions.Repositories.Customers;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);
}

using JacksonVeroneze.NET.Pagination.Offset;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;

namespace NttBankApi.Application.Abstractions.Repositories.Customers;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    Task<Page<Customer>> GetPagedAsync(
        CustomerPagedFilter filter,
        CancellationToken cancellationToken);

    void Delete(Customer entity);
}

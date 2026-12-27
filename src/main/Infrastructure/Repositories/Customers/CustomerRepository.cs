using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Enums;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;
using NttBankApi.Infrastructure.Builders.Filters;
using NttBankApi.Infrastructure.Context;

namespace NttBankApi.Infrastructure.Repositories.Customers;

public sealed class CustomerRepository(
    IEfCoreRepository<Customer, DefaultDbContext> efRepository) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        return efRepository.GetByIdAsync(
            filter => filter.Id == id, cancellationToken);
    }

    public Task<Page<Customer>> GetPagedAsync(
        CustomerPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        Expression<Func<Customer, bool>> expression =
            CustomerPagedFilterBuilder.Create(filter).Build();

        return efRepository.GetPagedAsync(
            filter.Pagination!,
            expression,
            account => account.Id,
            cancellationToken);
    }

    public void Delete(Customer entity)
    {
        efRepository.Delete(entity);
    }
}

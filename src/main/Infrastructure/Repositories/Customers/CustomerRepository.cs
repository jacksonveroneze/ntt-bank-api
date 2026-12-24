using System.Linq.Expressions;
using JacksonVeroneze.NET.EntityFramework.Interfaces;
using JacksonVeroneze.NET.Pagination.Enums;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Pagination.Offset.Extensions;
using Microsoft.EntityFrameworkCore;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.Common.Filters;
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

    public async Task<Page<Customer>> GetPagedAsync(
        CustomerPagedFilter filter,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);

        PaginationParameters pagination = filter.Pagination
            ?? throw new ArgumentException(
                "Pagination is required.", nameof(filter));

        IQueryable<Customer> query = ApplyFilter(
            efRepository.DbSet.AsNoTracking(), filter);

        int count = await query
            .CountAsync(cancellationToken);

        Customer[] data = await ApplyOrderAndPage(query, pagination)
            .ToArrayAsync(cancellationToken);

        return data.ToPage(pagination, count);
    }

    public async Task<bool> DeleteByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        int affected = await efRepository.DbSet
            .Where(customer => customer.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affected > 0;
    }

    internal static IQueryable<Customer> ApplyFilter(
        IQueryable<Customer> query,
        CustomerPagedFilter filter)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(filter);

        if (filter.Gender is not null)
        {
            query = query.Where(customer => customer.Gender == filter.Gender);
        }

        if (filter.Status is not null)
        {
            query = query.Where(customer => customer.Status == filter.Status);
        }

        return query;
    }

    internal static IQueryable<Customer> ApplyOrderAndPage(
        IQueryable<Customer> query,
        PaginationParameters pagination)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(pagination);

        long offset = (pagination.Page - 1L) * pagination.PageSize;

        if (offset > int.MaxValue)
        {
            return query.Take(0);
        }

        return ApplyOrder(query, pagination)
            .ThenBy(customer => customer.Id)
            .Skip((int)offset)
            .Take(pagination.PageSize);
    }

    private static IOrderedQueryable<Customer> ApplyOrder(
        IQueryable<Customer> query,
        PaginationParameters pagination)
    {
        bool descending = pagination.Direction == SortDirection.Descending;

        if (string.Equals(pagination.OrderBy,
                nameof(Customer.Name), StringComparison.OrdinalIgnoreCase))
        {
            return OrderByKey(query, customer => customer.Name, descending);
        }

        if (string.Equals(pagination.OrderBy,
                nameof(Customer.CreatedAt), StringComparison.OrdinalIgnoreCase))
        {
            return OrderByKey(query, customer => customer.CreatedAt, descending);
        }

        return OrderByKey(query, customer => customer.Id, descending);
    }

    private static IOrderedQueryable<Customer> OrderByKey<TKey>(
        IQueryable<Customer> query,
        Expression<Func<Customer, TKey>> keySelector,
        bool descending)
    {
        return descending
            ? query.OrderByDescending(keySelector)
            : query.OrderBy(keySelector);
    }
}

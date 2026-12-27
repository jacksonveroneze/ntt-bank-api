using System.Linq.Expressions;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;

namespace NttBankApi.Infrastructure.Builders.Filters;

public sealed class CustomerPagedFilterBuilder(
    CustomerPagedFilter filter)
{
    public static CustomerPagedFilterBuilder Create(
        CustomerPagedFilter filter)
    {
        return new CustomerPagedFilterBuilder(filter);
    }

    public Expression<Func<Customer, bool>> Build()
    {
        FilterBuilder<Customer> builder = new();

        if (filter.Gender is not null)
        {
            builder.And(conf => conf.Gender == filter.Gender);
        }

        if (filter.Status is not null)
        {
            builder.And(conf => conf.Status == filter.Status);
        }

        return builder.Build();
    }
}

using JacksonVeroneze.NET.Pagination.Offset;
using Mapster;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<GetCustomersPagedRequest, CustomerPagedFilter>()
            .Map(dest => dest.Gender, src => src.Gender)
            .Map(dest => dest.Status, src => src.Status)
            .Map(dest => dest.Pagination, src => src);

        // Page/PageSize garantidos pelo Validator (NotNull); sem `!` (CONV-003)
        config.NewConfig<GetCustomersPagedRequest, PaginationParameters>()
            .ConstructUsing(src =>
                new PaginationParameters(
                    src.Page.GetValueOrDefault(),
                    src.PageSize.GetValueOrDefault(),
                    src.OrderBy,
                    src.Order));

        config.NewConfig<Page<Customer>, GetCustomersPagedResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.PageInfo);
    }
}

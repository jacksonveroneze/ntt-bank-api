using Mapster;
using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Customers.Common.Models;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;

namespace NttBankApi.Api.Endpoints.Customers.v1.Models;

public sealed class GetCustomersPagedRestMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        // null do cliente mantém o default do PagedRequest (Page 1, PageSize 20)
        config.NewConfig<GetCustomersPagedRestRequest, GetCustomersPagedRequest>()
            .IgnoreNullValues(true)
            .Map(dest => dest.Page, src => src.Page)
            .Map(dest => dest.PageSize, src => src.PageSize)
            .Map(dest => dest.OrderBy, src => src.OrderBy)
            .Map(dest => dest.Order, src => src.Order)
            .Map(dest => dest.Gender, src => src.Gender)
            .Map(dest => dest.Status, src => src.Status);

        // tipos aninhados mapeados para si mesmos, exigidos por RequireExplicitMapping
        config.NewConfig<CustomerResponse, CustomerResponse>();
        config.NewConfig<PageInfoResponse, PageInfoResponse>();

        config.NewConfig<GetCustomersPagedResponse, GetCustomersPagedRestResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.Pagination);
    }
}

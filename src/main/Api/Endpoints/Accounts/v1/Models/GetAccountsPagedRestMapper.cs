using Mapster;
using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Accounts.Common.Models;
using NttBankApi.Application.Features.Accounts.GetAccountsPaged;

namespace NttBankApi.Api.Endpoints.Accounts.v1.Models;

public sealed class GetAccountsPagedRestMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        // null do cliente mantém o default do PagedRequest (Page 1, PageSize 20)
        config.NewConfig<GetAccountsPagedRestRequest, GetAccountsPagedRequest>()
            .IgnoreNullValues(true)
            .Map(dest => dest.Page, src => src.Page)
            .Map(dest => dest.PageSize, src => src.PageSize)
            .Map(dest => dest.OrderBy, src => src.OrderBy)
            .Map(dest => dest.Order, src => src.Order)
            .Map(dest => dest.CustomerId, src => src.CustomerId)
            .Map(dest => dest.AccountType, src => src.AccountType);

        // tipos aninhados mapeados para si mesmos, exigidos por RequireExplicitMapping
        config.NewConfig<AccountResponse, AccountResponse>();
        config.NewConfig<PageInfoResponse, PageInfoResponse>();

        config.NewConfig<GetAccountsPagedResponse, GetAccountsPagedRestResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.Pagination);
    }
}

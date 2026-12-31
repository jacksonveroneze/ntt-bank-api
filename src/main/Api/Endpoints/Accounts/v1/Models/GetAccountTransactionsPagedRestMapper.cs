using Mapster;
using NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;

namespace NttBankApi.Api.Endpoints.Accounts.v1.Models;

public sealed class GetAccountTransactionsPagedRestMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        // null do cliente mantém o default do PagedRequest (Page 1, PageSize 20)
        config.NewConfig<GetAccountTransactionsPagedRestRequest, GetAccountTransactionsPagedRequest>()
            .IgnoreNullValues(true)
            .Map(dest => dest.AccountId, src => src.AccountId)
            .Map(dest => dest.FromDate, src => src.FromDate)
            .Map(dest => dest.ToDate, src => src.ToDate)
            .Map(dest => dest.Page, src => src.Page)
            .Map(dest => dest.PageSize, src => src.PageSize)
            // a ordem é fixa: o cliente não a escolhe
            .Ignore(dest => dest.OrderBy)
            .Ignore(dest => dest.Order);
    }
}

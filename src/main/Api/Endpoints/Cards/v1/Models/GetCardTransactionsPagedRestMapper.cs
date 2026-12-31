using Mapster;
using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Transactions.Common.Models;
using NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;

namespace NttBankApi.Api.Endpoints.Cards.v1.Models;

public sealed class GetCardTransactionsPagedRestMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        // null do cliente mantém o default do PagedRequest (Page 1, PageSize 20)
        config.NewConfig<GetCardTransactionsPagedRestRequest, GetCardTransactionsPagedRequest>()
            .IgnoreNullValues(true)
            .Map(dest => dest.CardId, src => src.CardId)
            .Map(dest => dest.FromDate, src => src.FromDate)
            .Map(dest => dest.ToDate, src => src.ToDate)
            .Map(dest => dest.Page, src => src.Page)
            .Map(dest => dest.PageSize, src => src.PageSize)
            // a ordem é fixa: o cliente não a escolhe
            .Ignore(dest => dest.OrderBy)
            .Ignore(dest => dest.Order);

        // tipos aninhados mapeados para si mesmos, exigidos por RequireExplicitMapping
        config.NewConfig<CardTransactionsResponse, CardTransactionsResponse>();
        config.NewConfig<PageInfoResponse, PageInfoResponse>();

        config.NewConfig<GetCardTransactionsPagedResponse, GetCardTransactionsPagedRestResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.Pagination);
    }
}

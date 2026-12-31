using JacksonVeroneze.NET.Pagination.Offset;
using Mapster;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public sealed class GetCardsPagedMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<GetCardsPagedRequest, CardPagedFilter>()
            .Map(dest => dest.CustomerId, src => src.CustomerId)
            .Map(dest => dest.Pagination, src => src);

        // Page/PageSize garantidos pelo Validator (NotNull); sem `!` (CONV-003)
        config.NewConfig<GetCardsPagedRequest, PaginationParameters>()
            .ConstructUsing(src =>
                new PaginationParameters(
                    src.Page.GetValueOrDefault(),
                    src.PageSize.GetValueOrDefault(),
                    src.OrderBy,
                    src.Order));

        config.NewConfig<Page<Card>, GetCardsPagedResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.PageInfo);
    }
}

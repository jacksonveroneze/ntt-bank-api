using Mapster;
using NttBankApi.Application.Features.Cards.Common.Models;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Application.Features.Cards.Common.Mappers;

public sealed class CardResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<Card, CardResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.AccountId, src => src.AccountId)
            .Map(dest => dest.CardType, src => src.CardType)
            .Map(dest => dest.ExpirationDate, src => src.ExpirationDate);
    }
}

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
            .Map(dest => dest.CustomerId, src => src.CustomerId)
            .Map(dest => dest.AccountId, src => src.AccountId)
            .Map(dest => dest.CardType, src => src.CardType)
            .Map(dest => dest.IssueDate, src => src.IssueDate)
            .Map(dest => dest.ExpiryDate, src => src.ExpiryDate)
            .Map(dest => dest.CreditLimit, src => src.CreditLimit)
            .Map(dest => dest.Status, src => src.Status);
    }
}

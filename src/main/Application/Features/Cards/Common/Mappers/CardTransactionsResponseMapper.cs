using Mapster;
using NttBankApi.Application.Features.Cards.Common.Models;
using NttBankApi.Domain.Cards;

namespace NttBankApi.Application.Features.Cards.Common.Mappers;

public sealed class CardTransactionsResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<CardTransactions, CardTransactionsResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.CardId, src => src.CardId)
            .Map(dest => dest.TxnDate, src => src.TxnDate)
            .Map(dest => dest.MerchantCategory, src => src.MerchantCategory)
            .Map(dest => dest.Amount, src => src.Amount)
            .Map(dest => dest.IsFraud, src => src.IsFraud);
    }
}

using Mapster;
using NttBankApi.Application.Features.Transactions.Common.Models;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Application.Features.Transactions.Common.Mappers;

public sealed class AccountTransactionsResponseMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<AccountTransactions, AccountTransactionsResponse>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.AccountId, src => src.AccountId)
            .Map(dest => dest.TxnDate, src => src.TxnDate)
            .Map(dest => dest.TxnType, src => src.TxnType)
            .Map(dest => dest.Amount, src => src.Amount)
            .Map(dest => dest.Channel, src => src.Channel)
            .Map(dest => dest.MerchantCategory, src => src.MerchantCategory);
    }
}

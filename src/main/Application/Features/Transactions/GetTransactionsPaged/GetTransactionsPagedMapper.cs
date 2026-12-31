using JacksonVeroneze.NET.Pagination.Offset;
using Mapster;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Domain.Transactions;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public sealed class GetTransactionsPagedMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        config.NewConfig<GetTransactionsPagedRequest, AccountTransactionsPagedFilter>()
            .Map(dest => dest.AccountId, src => src.AccountId)
            .Map(dest => dest.FromDate, src => src.FromDate)
            .Map(dest => dest.ToDate, src => src.ToDate)
            .Map(dest => dest.Pagination, src => src);

        // Page/PageSize garantidos pelo Validator (NotNull); sem `!` (CONV-003)
        config.NewConfig<GetTransactionsPagedRequest, PaginationParameters>()
            .ConstructUsing(src =>
                new PaginationParameters(
                    src.Page.GetValueOrDefault(),
                    src.PageSize.GetValueOrDefault(),
                    src.OrderBy,
                    src.Order));

        config.NewConfig<Page<AccountTransactions>, GetTransactionsPagedResponse>()
            .Map(dest => dest.Data, src => src.Data)
            .Map(dest => dest.Pagination, src => src.PageInfo);
    }
}

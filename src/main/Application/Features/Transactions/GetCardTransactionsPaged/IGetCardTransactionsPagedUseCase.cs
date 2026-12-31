using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;

public interface IGetCardTransactionsPagedUseCase :
    IUseCase<GetCardTransactionsPagedRequest, Result.Result<GetCardTransactionsPagedResponse>>;

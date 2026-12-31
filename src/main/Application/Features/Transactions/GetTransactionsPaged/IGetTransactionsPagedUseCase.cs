using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Transactions.GetTransactionsPaged;

public interface IGetTransactionsPagedUseCase :
    IUseCase<GetTransactionsPagedRequest, Result.Result<GetTransactionsPagedResponse>>;

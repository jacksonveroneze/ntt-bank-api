using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountTransactionsPaged;

public interface IGetAccountTransactionsPagedUseCase :
    IUseCase<GetAccountTransactionsPagedRequest, Result.Result<GetAccountTransactionsPagedResponse>>;

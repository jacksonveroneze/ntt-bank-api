using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountsPaged;

public interface IGetAccountsPagedUseCase :
    IUseCase<GetAccountsPagedRequest, Result.Result<GetAccountsPagedResponse>>;

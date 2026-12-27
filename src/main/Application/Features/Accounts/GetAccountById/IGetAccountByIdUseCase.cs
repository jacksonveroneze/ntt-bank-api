using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public interface IGetAccountByIdUseCase :
    IUseCase<GetAccountByIdRequest, Result.Result<GetAccountByIdResponse>>;

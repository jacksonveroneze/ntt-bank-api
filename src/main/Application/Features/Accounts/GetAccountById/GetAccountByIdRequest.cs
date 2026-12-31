using NttBankApi.Application.Abstractions.UseCases;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public sealed record GetAccountByIdRequest(
    int Id) : IBaseRequest;

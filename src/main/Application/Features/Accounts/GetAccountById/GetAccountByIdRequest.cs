using NttBankApi.Application.Abstractions.UseCases;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public sealed record GetAccountByIdRequest(
    string Id) : IBaseRequest;

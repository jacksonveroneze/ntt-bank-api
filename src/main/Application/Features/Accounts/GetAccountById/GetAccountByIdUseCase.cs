using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Domain.Accounts;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Accounts.GetAccountById;

public sealed class GetAccountByIdUseCase(
    IMapper mapper,
    IAccountRepository repository) : IGetAccountByIdUseCase
{
    public async Task<Result.Result<GetAccountByIdResponse>> ExecuteAsync(
        GetAccountByIdRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await repository
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            return Result.Result<GetAccountByIdResponse>
                .FromNotFound(DomainErrors.AccountError.NotFound);
        }

        var response = mapper
            .Map<Account, GetAccountByIdResponse>(entity);

        return Result.Result<GetAccountByIdResponse>
            .WithSuccess(response);
    }
}

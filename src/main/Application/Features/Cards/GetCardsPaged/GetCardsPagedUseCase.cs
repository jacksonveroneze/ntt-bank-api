using System.Globalization;
using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Cards.Common.Filters;
using NttBankApi.Domain.Cards;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public sealed class GetCardsPagedUseCase(
    IMapper mapper,
    ICustomerRepository customerRepository,
    IAccountRepository accountRepository,
    ICardRepository cardRepository) : IGetCardsPagedUseCase
{
    public async Task<Result.Result<GetCardsPagedResponse>> ExecuteAsync(
        GetCardsPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = await customerRepository
            .GetByIdAsync(request.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Result.Result<GetCardsPagedResponse>
                .FromNotFound(DomainErrors.CustomerError.NotFound);
        }

        var ownedAccountIds = await accountRepository
            .GetIdsByCustomerIdAsync(request.CustomerId, cancellationToken);

        // cards ainda trata account_id como texto
        var accountIds = ownedAccountIds
            .Select(accountId => accountId.ToString(CultureInfo.InvariantCulture))
            .ToArray();

        var filter = mapper
            .Map<GetCardsPagedRequest, CardPagedFilter>(request) with
        {
            AccountIds = accountIds,
        };

        var page = await cardRepository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<Card>, GetCardsPagedResponse>(page);

        return Result.Result<GetCardsPagedResponse>
            .WithSuccess(response);
    }
}

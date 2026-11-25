using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.GetCustomerById;

public sealed class GetCustomerByIdUseCase(
    IMapper mapper,
    ICustomerRepository repository) : IGetCustomerByIdUseCase
{
    public async Task<Result.Result<GetCustomerByIdResponse>> ExecuteAsync(
        GetCustomerByIdRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await repository
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            return Result.Result<GetCustomerByIdResponse>
                .FromNotFound(DomainErrors.CustomerError.NotFound);
        }

        var response = mapper
            .Map<Customer, GetCustomerByIdResponse>(entity);

        return Result.Result<GetCustomerByIdResponse>
            .WithSuccess(response);
    }
}

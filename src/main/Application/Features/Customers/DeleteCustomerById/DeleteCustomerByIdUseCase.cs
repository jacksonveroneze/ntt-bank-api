using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Domain.Errors;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.DeleteCustomerById;

public sealed class DeleteCustomerByIdUseCase(
    ICustomerRepository repository) : IDeleteCustomerByIdUseCase
{
    public async Task<Result.Result> ExecuteAsync(
        DeleteCustomerByIdRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var entity = await repository
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            return Result.Result
                .FromNotFound(DomainErrors.CustomerError.NotFound);
        }

        bool deleted = await repository
            .DeleteByIdAsync(request.Id, cancellationToken);

        return deleted
            ? Result.Result.WithSuccess()
            : Result.Result.FromNotFound(DomainErrors.CustomerError.NotFound);
    }
}

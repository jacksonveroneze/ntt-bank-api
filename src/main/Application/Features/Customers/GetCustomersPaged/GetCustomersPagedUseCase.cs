using JacksonVeroneze.NET.Pagination.Offset;
using MapsterMapper;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Domain.Customers;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedUseCase(
    IMapper mapper,
    ICustomerRepository repository) : IGetCustomersPagedUseCase
{
    public async Task<Result.Result<GetCustomersPagedResponse>> ExecuteAsync(
        GetCustomersPagedRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var filter = mapper
            .Map<GetCustomersPagedRequest, CustomerPagedFilter>(request);

        var page = await repository
            .GetPagedAsync(filter, cancellationToken);

        var response = mapper
            .Map<Page<Customer>, GetCustomersPagedResponse>(page);

        return Result.Result<GetCustomersPagedResponse>
            .WithSuccess(response);
    }
}

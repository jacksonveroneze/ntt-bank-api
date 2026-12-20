using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public interface IGetCustomersPagedUseCase :
    IUseCase<GetCustomersPagedRequest, Result.Result<GetCustomersPagedResponse>>;

using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.GetCustomerById;

public interface IGetCustomerByIdUseCase :
    IUseCase<GetCustomerByIdRequest, Result.Result<GetCustomerByIdResponse>>;

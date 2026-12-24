using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Customers.DeleteCustomerById;

public interface IDeleteCustomerByIdUseCase :
    IUseCase<DeleteCustomerByIdRequest, Result.Result>;

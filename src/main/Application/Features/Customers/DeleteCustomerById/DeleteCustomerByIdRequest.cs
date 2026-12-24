using NttBankApi.Application.Abstractions.UseCases;

namespace NttBankApi.Application.Features.Customers.DeleteCustomerById;

public sealed record DeleteCustomerByIdRequest(
    int Id) : IBaseRequest;

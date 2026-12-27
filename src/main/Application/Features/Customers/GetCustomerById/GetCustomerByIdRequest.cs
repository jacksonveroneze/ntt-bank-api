using NttBankApi.Application.Abstractions.UseCases;

namespace NttBankApi.Application.Features.Customers.GetCustomerById;

public sealed record GetCustomerByIdRequest(
    string Id) : IBaseRequest;

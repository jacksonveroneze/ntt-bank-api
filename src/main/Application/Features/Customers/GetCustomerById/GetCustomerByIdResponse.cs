using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Customers.Common.Models;

namespace NttBankApi.Application.Features.Customers.GetCustomerById;

public sealed record GetCustomerByIdResponse
    : DataResponse<CustomerResponse>;

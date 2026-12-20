using NttBankApi.Application.Common.Models.Response;
using NttBankApi.Application.Features.Customers.Common.Models;

namespace NttBankApi.Application.Features.Customers.GetCustomersPaged;

public sealed record GetCustomersPagedResponse
    : PagedResponse<List<CustomerResponse>>;

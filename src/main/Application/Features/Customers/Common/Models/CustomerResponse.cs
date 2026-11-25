using NttBankApi.Domain.Enums;

namespace NttBankApi.Application.Features.Customers.Common.Models;

public sealed record CustomerResponse(
    int Id,
    string Name,
    string Email,
    string City,
    string State,
    DateOnly JoinDate,
    DateTimeOffset CreatedAt,
    Gender Gender,
    CustomerStatus Status);

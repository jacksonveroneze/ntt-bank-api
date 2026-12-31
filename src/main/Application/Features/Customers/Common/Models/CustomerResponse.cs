using NttBankApi.Domain.Enums;

namespace NttBankApi.Application.Features.Customers.Common.Models;

public sealed record CustomerResponse(
    int Id,
    string? Name,
    Gender? Gender,
    DateOnly? DateOfBirth,
    string? City,
    string? State,
    string? Phone,
    string? Email,
    string? Occupation,
    decimal? AnnualIncome,
    DateOnly? JoinDate,
    int? CreditScore);

using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Domain.Customers;

public sealed class Customer
{
    public int Id { get; init; }

    public string? Name { get; init; }

    public Gender? Gender { get; init; }

    public DateOnly? DateOfBirth { get; init; }

    public string? City { get; init; }

    public string? State { get; init; }

    public string? Phone { get; init; }

    public Email? Email { get; init; }

    public string? Occupation { get; init; }

    public decimal? AnnualIncome { get; init; }

    public DateOnly? JoinDate { get; init; }

    public int? CreditScore { get; init; }
}

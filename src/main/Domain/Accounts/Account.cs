namespace NttBankApi.Domain.Accounts;

public sealed class Account
{
    public int Id { get; init; }

    public int? CustomerId { get; init; }

    public int? BranchId { get; init; }

    public string? AccountType { get; init; }

    public decimal? Balance { get; init; }

    public DateOnly? OpenDate { get; init; }

    public string? Status { get; init; }
}

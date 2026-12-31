using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Accounts;

public sealed class Account
{
    public int Id { get; }

    public int? CustomerId { get; }

    public int? BranchId { get; }

    public string? AccountType { get; }

    public decimal? Balance { get; }

    public DateOnly? OpenDate { get; }

    public string? Status { get; }

    private Account(
        int? customerId, int? branchId, string? accountType,
        decimal? balance, DateOnly? openDate, string? status)
    {
        CustomerId = customerId;
        BranchId = branchId;
        AccountType = accountType;
        Balance = balance;
        OpenDate = openDate;
        Status = status;
    }

    public static Result<Account> Create(
        int? customerId, int? branchId, string? accountType,
        decimal? balance, DateOnly? openDate, string? status)
    {
        return Result<Account>.WithSuccess(
            new Account(customerId, branchId, accountType, balance, openDate, status));
    }
}

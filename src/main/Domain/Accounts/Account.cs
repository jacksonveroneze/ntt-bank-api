using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Domain.Accounts;

public sealed class Account
{
    public string Id { get; } = string.Empty;

    public string? CustomerId { get; }

    public string? AccountType { get; }

    public Money? Balance { get; }

    public DateTimeOffset? OpenDate { get; }

    private Account( 
        string? customerId, string? accountType,
        Money? balance, DateTimeOffset? openDate)
    {
        CustomerId = customerId;
        AccountType = accountType;
        Balance = balance;
        OpenDate = openDate;
    }

    public static Result<Account> Create(
        string? customerId, string? accountType,
        Money? balance, DateTimeOffset? openDate)
    {
        return Result<Account>.WithSuccess(
            new Account(customerId, accountType, balance, openDate));
    }
}

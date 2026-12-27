using JacksonVeroneze.NET.Result;
using NttBankApi.Domain.ValueObjects;

namespace NttBankApi.Domain.Accounts;

public sealed class Account
{
    private const int IdMaxLength = 20;

    private static readonly Error IdInvalid =
        Error.Create("Account.IdInvalid",
            "Id is required and must have at most 20 characters.");

    public string Id { get; }

    public string? CustomerId { get; }

    public string? AccountType { get; }

    public Money? Balance { get; }

    public DateTimeOffset? OpenDate { get; }

    private Account(string id, string? customerId,
        string? accountType, Money? balance, DateTimeOffset? openDate)
    {
        Id = id;
        CustomerId = customerId;
        AccountType = accountType;
        Balance = balance;
        OpenDate = openDate;
    }

    public static Result<Account> Create(string id, string? customerId,
        string? accountType, Money? balance, DateTimeOffset? openDate)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Length > IdMaxLength)
        {
            return Result<Account>.FromInvalid(IdInvalid);
        }

        return Result<Account>.WithSuccess(
            new Account(id, customerId, accountType, balance, openDate));
    }
}

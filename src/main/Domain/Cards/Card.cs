using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Cards;

public sealed class Card
{
    public int Id { get; }

    public int? CustomerId { get; }

    public int? AccountId { get; }

    public string? CardType { get; }

    public DateOnly? IssueDate { get; }

    public DateOnly? ExpiryDate { get; }

    public decimal? CreditLimit { get; }

    public string? Status { get; }

    private Card(
        int id, int? customerId, int? accountId, string? cardType,
        DateOnly? issueDate, DateOnly? expiryDate,
        decimal? creditLimit, string? status)
    {
        Id = id;
        CustomerId = customerId;
        AccountId = accountId;
        CardType = cardType;
        IssueDate = issueDate;
        ExpiryDate = expiryDate;
        CreditLimit = creditLimit;
        Status = status;
    }

    public static Result<Card> Create(
        int id, int? customerId, int? accountId, string? cardType,
        DateOnly? issueDate, DateOnly? expiryDate,
        decimal? creditLimit, string? status)
    {
        return Result<Card>.WithSuccess(
            new Card(id, customerId, accountId, cardType,
                issueDate, expiryDate, creditLimit, status));
    }
}

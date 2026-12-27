using JacksonVeroneze.NET.Result;

namespace NttBankApi.Domain.Cards;

public sealed class Card
{
    public string Id { get; }

    public string? AccountId { get; }

    public string? CardType { get; }

    public DateTimeOffset? ExpirationDate { get; }

    private Card(
        string id, string? accountId,
        string? cardType, DateTimeOffset? expirationDate)
    {
        Id = id;
        AccountId = accountId;
        CardType = cardType;
        ExpirationDate = expirationDate;
    }

    public static Result<Card> Create(
        string id, string? accountId,
        string? cardType, DateTimeOffset? expirationDate)
    {
        return Result<Card>.WithSuccess(
            new Card(id, accountId, cardType, expirationDate));
    }
}

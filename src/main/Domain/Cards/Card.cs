namespace NttBankApi.Domain.Cards;

public sealed class Card
{
    public int Id { get; init; }

    public int? CustomerId { get; init; }

    public int? AccountId { get; init; }

    public string? CardType { get; init; }

    public DateOnly? IssueDate { get; init; }

    public DateOnly? ExpiryDate { get; init; }

    public decimal? CreditLimit { get; init; }

    public string? Status { get; init; }
}

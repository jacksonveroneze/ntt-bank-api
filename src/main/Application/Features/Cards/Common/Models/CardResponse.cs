namespace NttBankApi.Application.Features.Cards.Common.Models;

public sealed record CardResponse(
    int Id,
    int? CustomerId,
    int? AccountId,
    string? CardType,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    decimal? CreditLimit,
    string? Status);

namespace NttBankApi.Application.Features.Cards.Common.Models;

public sealed record CardResponse(
    string Id,
    string? AccountId,
    string? CardType,
    DateTimeOffset? ExpirationDate);

using Mapster;
using NttBankApi.Application.Features.Transactions.Common.Mappers;
using NttBankApi.Application.Features.Transactions.Common.Models;
using NttBankApi.Domain.Transactions;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Transactions.Common.Mappers;

public sealed class CardTransactionsResponseMapperTests
{
    // CA-01
    [Fact]
    public void Register_SampleTransaction_MapsEveryMember()
    {
        // Arrange
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };
        config.Apply(new CardTransactionsResponseMapper());
        config.Compile();

        CardTransactions transaction = new CardTransactions
        {
            Id = 7,
            CardId = 1,
            TxnDate = new DateOnly(2026, 1, 31),
            MerchantCategory = "grocery",
            Amount = 10.50m,
            IsFraud = 1,
        };

        // Act
        CardTransactionsResponse response = transaction
            .Adapt<CardTransactionsResponse>(config);

        // Assert
        response.ShouldBe(new CardTransactionsResponse(
            7, 1, new DateOnly(2026, 1, 31), "grocery", 10.50m, 1));
    }
}

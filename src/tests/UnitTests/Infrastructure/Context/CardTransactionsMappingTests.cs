using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NttBankApi.Domain.Transactions;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Context;

public sealed class CardTransactionsMappingTests
{
    // CA-01
    [Fact]
    public void Model_Ca01Transaction_MatchesTableColumns()
    {
        // Arrange
        DbContextOptions<DefaultDbContext> options =
            new DbContextOptionsBuilder<DefaultDbContext>()
                .UseNpgsql("Host=database.invalid")
                .UseSnakeCaseNamingConvention()
                .Options;

        using DefaultDbContext context = new(options);

        // Act
        IEntityType entity = context.Model
            .FindEntityType(typeof(CardTransactions))
            .ShouldNotBeNull();

        StoreObjectIdentifier table = StoreObjectIdentifier
            .Table("card_transactions", "bank_schema");

        // Assert
        entity.GetSchema().ShouldBe("bank_schema");
        entity.GetTableName().ShouldBe("card_transactions");
        entity.FindPrimaryKey().ShouldNotBeNull().Properties
            .Select(property => property.GetColumnName(table))
            .ShouldBe(["card_txn_id"]);
        entity.FindProperty(nameof(CardTransactions.Id)).ShouldNotBeNull()
            .ValueGenerated.ShouldBe(ValueGenerated.Never);
        entity.GetProperties()
            .Select(property =>
                $"{property.GetColumnName(table)}|{property.GetColumnType()}"
                + $"|{property.IsColumnNullable(table)}")
            .ShouldBe(
            [
                "card_txn_id|bigint|False",
                "card_id|integer|True",
                "txn_date|date|True",
                "merchant_category|character varying(30)|True",
                "amount|numeric(12,2)|True",
                "is_fraud|smallint|True",
            ], ignoreOrder: true);
    }
}

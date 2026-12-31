using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NttBankApi.Domain.Cards;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Context;

public sealed class CardMappingTests
{
    // CA-01
    [Fact]
    public void Model_Ca01Card_MatchesTableColumns()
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
            .FindEntityType(typeof(Card))
            .ShouldNotBeNull();

        StoreObjectIdentifier table = StoreObjectIdentifier
            .Table("cards", "bank_schema");

        // Assert
        entity.GetSchema().ShouldBe("bank_schema");
        entity.GetTableName().ShouldBe("cards");
        entity.FindPrimaryKey().ShouldNotBeNull().Properties
            .Select(property => property.GetColumnName(table))
            .ShouldBe(["card_id"]);
        entity.FindProperty(nameof(Card.Id)).ShouldNotBeNull()
            .ValueGenerated.ShouldBe(ValueGenerated.Never);
        entity.GetProperties()
            .Select(property =>
                $"{property.GetColumnName(table)}|{property.GetColumnType()}"
                + $"|{property.IsColumnNullable(table)}")
            .ShouldBe(
            [
                "card_id|integer|False",
                "customer_id|integer|True",
                "account_id|integer|True",
                "card_type|character varying(30)|True",
                "issue_date|date|True",
                "expiry_date|date|True",
                "credit_limit|numeric(12,2)|True",
                "status|character varying(20)|True",
            ], ignoreOrder: true);
    }
}

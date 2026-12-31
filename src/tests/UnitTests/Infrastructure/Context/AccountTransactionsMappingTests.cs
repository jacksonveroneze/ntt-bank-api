using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NttBankApi.Domain.Transactions;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Context;

public sealed class AccountTransactionsMappingTests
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
            .FindEntityType(typeof(AccountTransactions))
            .ShouldNotBeNull();

        StoreObjectIdentifier table = StoreObjectIdentifier
            .Table("transactions", "bank_schema");

        // Assert
        entity.GetSchema().ShouldBe("bank_schema");
        entity.GetTableName().ShouldBe("transactions");
        entity.FindPrimaryKey().ShouldNotBeNull().Properties
            .Select(property => property.GetColumnName(table))
            .ShouldBe(["transaction_id"]);
        entity.FindProperty(nameof(AccountTransactions.Id)).ShouldNotBeNull()
            .ValueGenerated.ShouldBe(ValueGenerated.Never);
        entity.GetProperties()
            .Select(property =>
                $"{property.GetColumnName(table)}|{property.GetColumnType()}"
                + $"|{property.IsColumnNullable(table)}")
            .ShouldBe(
            [
                "transaction_id|bigint|False",
                "account_id|integer|True",
                "txn_date|date|True",
                "txn_type|character varying(30)|True",
                "amount|numeric(12,2)|True",
                "channel|character varying(30)|True",
                "merchant_category|character varying(30)|True",
            ], ignoreOrder: true);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NttBankApi.Domain.Accounts;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Context;

public sealed class AccountMappingTests
{
    // CA-01
    [Fact]
    public void Model_Ca01Account_MatchesTableColumns()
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
            .FindEntityType(typeof(Account))
            .ShouldNotBeNull();

        StoreObjectIdentifier table = StoreObjectIdentifier
            .Table("accounts", "bank_schema");

        // Assert
        entity.GetSchema().ShouldBe("bank_schema");
        entity.GetTableName().ShouldBe("accounts");
        entity.FindPrimaryKey().ShouldNotBeNull().Properties
            .Select(property => property.GetColumnName(table))
            .ShouldBe(["account_id"]);
        entity.GetProperties()
            .Select(property =>
                $"{property.GetColumnName(table)}|{property.GetColumnType()}"
                + $"|{property.IsColumnNullable(table)}")
            .ShouldBe(
            [
                "account_id|integer|False",
                "customer_id|integer|True",
                "branch_id|integer|True",
                "account_type|character varying(30)|True",
                "balance|numeric(14,2)|True",
                "open_date|date|True",
                "status|character varying(20)|True",
            ], ignoreOrder: true);
    }
}

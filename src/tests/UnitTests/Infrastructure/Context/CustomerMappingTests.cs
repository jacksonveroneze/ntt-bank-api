using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NttBankApi.Domain.Customers;
using NttBankApi.Infrastructure.Context;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Infrastructure.Context;

public sealed class CustomerMappingTests
{
    // CA-01
    [Fact]
    public void Model_Ca01Customer_MatchesTableColumns()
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
            .FindEntityType(typeof(Customer))
            .ShouldNotBeNull();

        StoreObjectIdentifier table = StoreObjectIdentifier
            .Table("customers", "bank_schema");

        // Assert
        entity.GetSchema().ShouldBe("bank_schema");
        entity.GetTableName().ShouldBe("customers");
        entity.FindPrimaryKey().ShouldNotBeNull().Properties
            .Select(property => property.GetColumnName(table))
            .ShouldBe(["customer_id"]);
        entity.GetProperties()
            .Select(property =>
                $"{property.GetColumnName(table)}|{property.GetColumnType()}"
                + $"|{property.IsColumnNullable(table)}")
            .ShouldBe(
            [
                "customer_id|integer|False",
                "name|character varying(100)|True",
                "gender|character varying(10)|True",
                "date_of_birth|date|True",
                "city|character varying(50)|True",
                "state|character varying(50)|True",
                "phone|character varying(15)|True",
                "email|character varying(100)|True",
                "occupation|character varying(50)|True",
                "annual_income|numeric(14,2)|True",
                "join_date|date|True",
                "credit_score|integer|True",
            ], ignoreOrder: true);
    }
}

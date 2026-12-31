using Mapster;
using NttBankApi.Api.Endpoints.Cards.v1.Models;
using NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Cards.v1.Models;

public sealed class GetCardTransactionsPagedRestMapperTests
{
    [Fact]
    public void Register_ExplicitConfig_CompilesWithoutUnmappedMembers()
    {
        // Arrange
        TypeAdapterConfig config = CreateConfig();

        // Act
        Action act = () => config.Compile();

        // Assert
        act.ShouldNotThrow();
    }

    // CA-01
    [Fact]
    public void Map_NullPageAndPageSize_KeepsDefaults()
    {
        // Arrange
        TypeAdapterConfig config = CreateConfig();
        GetCardTransactionsPagedRestRequest request = new(1);

        // Act
        GetCardTransactionsPagedRequest result = request
            .Adapt<GetCardTransactionsPagedRequest>(config);

        // Assert
        result.Page.ShouldBe(1);
        result.PageSize.ShouldBe(20);
    }

    // CA-04, CA-08
    [Fact]
    public void Map_AllValues_CopiesThemToRequest()
    {
        // Arrange
        TypeAdapterConfig config = CreateConfig();
        GetCardTransactionsPagedRestRequest request = new(
            1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), 2, 5);

        // Act
        GetCardTransactionsPagedRequest result = request
            .Adapt<GetCardTransactionsPagedRequest>(config);

        // Assert
        result.CardId.ShouldBe(1);
        result.FromDate.ShouldBe(new DateOnly(2026, 1, 1));
        result.ToDate.ShouldBe(new DateOnly(2026, 1, 31));
        result.Page.ShouldBe(2);
        result.PageSize.ShouldBe(5);
    }

    private static TypeAdapterConfig CreateConfig()
    {
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };
        config.Apply(new GetCardTransactionsPagedRestMapper());

        return config;
    }
}

using Mapster;
using NttBankApi.Api.Endpoints.Accounts.v1.Models;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Accounts.v1.Models;

public sealed class GetAccountsPagedRestMapperTests
{
    [Fact]
    public void Register_RestMapper_CompilesWithoutUnmappedMembers()
    {
        // Arrange
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };
        new GetAccountsPagedRestMapper().Register(config);

        // Act
        Action act = () => config.Compile();

        // Assert
        act.ShouldNotThrow();
    }
}

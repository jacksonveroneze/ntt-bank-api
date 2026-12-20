using Mapster;
using MapsterMapper;
using NttBankApi.Api.Endpoints.Customers.v1.Models;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using Shouldly;
using Xunit;
using SortDirection = JacksonVeroneze.NET.Pagination.Enums.SortDirection;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1.Models;

public sealed class GetCustomersPagedRestMapperTests
{
    private readonly TypeAdapterConfig _config = new()
    {
        RequireExplicitMapping = true,
        RequireDestinationMemberSource = true,
    };

    public GetCustomersPagedRestMapperTests()
    {
        new GetCustomersPagedRestMapper().Register(_config);
    }

    // Cenário mínimo da skill create-endpoint: configuração compila
    [Fact]
    public void Register_RestMapper_CompilesWithoutUnmappedMembers()
    {
        // Arrange
        TypeAdapterConfig config = _config;

        // Act
        Action act = () => config.Compile();

        // Assert
        act.ShouldNotThrow();
    }

    // CA-17
    [Fact]
    public void Map_Ca17EmptyRestRequest_KeepsRequestDefaults()
    {
        // Arrange
        Mapper mapper = new(_config);

        // Act
        GetCustomersPagedRequest result = mapper
            .Map<GetCustomersPagedRestRequest, GetCustomersPagedRequest>(new());

        // Assert
        result.Page.ShouldBe(1);
        result.PageSize.ShouldBe(20);
        result.OrderBy.ShouldBe("Id");
        result.Order.ShouldBe(SortDirection.Ascending);
        result.Gender.ShouldBeNull();
        result.Status.ShouldBeNull();
    }
}

using System.Net;
using System.Text.Json;
using NttBankApi.Domain.Enums;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

public sealed class GetCustomersPagedEndpointTests : IDisposable
{
    private readonly CustomerApiFixture _fixture = new();

    public void Dispose()
    {
        _fixture.Dispose();
    }

    // CA-04
    [Fact]
    public async Task GetPaged_Ca04Customers_ReturnsAllFieldsOrderedByIdAsync()
    {
        // Arrange
        _fixture.Customers.Add(CustomerApiFixture.FullCustomer(2, Gender.Male));
        _fixture.Customers.Add(CustomerApiFixture.FullCustomer(1, Gender.Female));

        // Act
        using HttpResponseMessage response = await _fixture.GetAsync("/v1/customers");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = await CustomerApiFixture.ReadJsonAsync(response);
        JsonElement data = body.RootElement.GetProperty("data");
        data.EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32())
            .ShouldBe([1, 2]);
        CustomerApiFixture.FieldNames(data[0]).ShouldBe(CustomerApiFixture.AllFields);
    }

    // CA-04
    [Fact]
    public async Task GetPaged_Ca04GenderFilter_ReturnsOnlyMatchesAsync()
    {
        // Arrange
        _fixture.Customers.Add(CustomerApiFixture.FullCustomer(1, Gender.Female));
        _fixture.Customers.Add(CustomerApiFixture.FullCustomer(2, Gender.Male));

        // Act
        using HttpResponseMessage response = await _fixture.GetAsync(
            "/v1/customers?gender=Male&orderBy=id&order=Ascending");

        // Assert
        using JsonDocument body = await CustomerApiFixture.ReadJsonAsync(response);
        body.RootElement.GetProperty("data").EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32())
            .ShouldBe([2]);
    }

    // CA-03
    [Fact]
    public async Task GetPaged_Ca03OnlyKey_ReturnsOnlyIdAsync()
    {
        // Arrange
        _fixture.Customers.Add(CustomerApiFixture.EmptyCustomer(3));

        // Act
        using HttpResponseMessage response = await _fixture.GetAsync("/v1/customers");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = await CustomerApiFixture.ReadJsonAsync(response);
        CustomerApiFixture.FieldNames(body.RootElement.GetProperty("data")[0])
            .ShouldBe(["id"]);
    }

    // CA-05
    [Theory]
    [InlineData("orderBy=name")]
    [InlineData("orderBy=createdAt")]
    [InlineData("order=Descending")]
    public async Task GetPaged_Ca05UnsupportedOrder_ReturnsBadRequestAsync(string query)
    {
        // Act
        using HttpResponseMessage response = await _fixture.GetAsync($"/v1/customers?{query}");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        _fixture.Store.Invocations.ShouldBeEmpty();
    }
}

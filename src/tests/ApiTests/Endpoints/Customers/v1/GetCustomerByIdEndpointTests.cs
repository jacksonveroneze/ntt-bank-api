using System.Net;
using System.Text.Json;
using NttBankApi.Domain.Enums;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

public sealed class GetCustomerByIdEndpointTests : IDisposable
{
    private readonly CustomerApiFixture _fixture = new();

    public void Dispose()
    {
        _fixture.Dispose();
    }

    // CA-02
    [Fact]
    public async Task GetById_Ca02FullCustomer_ReturnsAllFieldsAsync()
    {
        // Arrange
        _fixture.Customers.Add(CustomerApiFixture.FullCustomer(1, Gender.Female));

        // Act
        using HttpResponseMessage response = await _fixture.GetAsync("/v1/customers/1");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = await CustomerApiFixture.ReadJsonAsync(response);
        JsonElement data = body.RootElement.GetProperty("data");
        CustomerApiFixture.FieldNames(data).ShouldBe(CustomerApiFixture.AllFields);
        data.GetProperty("id").GetInt32().ShouldBe(1);
        data.GetProperty("gender").GetString().ShouldBe("Female");
        data.GetProperty("dateOfBirth").GetString().ShouldBe("1990-05-20");
        data.GetProperty("email").GetString().ShouldBe("synthetic@example.test");
        data.GetProperty("annualIncome").GetDecimal().ShouldBe(1234.56m);
        data.GetProperty("creditScore").GetInt32().ShouldBe(700);
    }

    // CA-03
    [Fact]
    public async Task GetById_Ca03OnlyKey_ReturnsOnlyIdAsync()
    {
        // Arrange
        _fixture.Customers.Add(CustomerApiFixture.EmptyCustomer(2));

        // Act
        using HttpResponseMessage response = await _fixture.GetAsync("/v1/customers/2");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = await CustomerApiFixture.ReadJsonAsync(response);
        CustomerApiFixture.FieldNames(body.RootElement.GetProperty("data"))
            .ShouldBe(["id"]);
    }

    // CA-08
    [Fact]
    public async Task GetById_Ca08NonNumericId_ReturnsNotFoundAsync()
    {
        // Act
        using HttpResponseMessage response = await _fixture.GetAsync("/v1/customers/abc");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _fixture.Store.Invocations.ShouldBeEmpty();
    }
}

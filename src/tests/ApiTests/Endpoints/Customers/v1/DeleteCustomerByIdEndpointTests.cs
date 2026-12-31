using System.Net;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

public sealed class DeleteCustomerByIdEndpointTests : IDisposable
{
    private readonly CustomerApiFixture _fixture = new();

    public void Dispose()
    {
        _fixture.Dispose();
    }

    // CA-08
    [Fact]
    public async Task Delete_Ca08NonNumericId_ReturnsNotFoundAsync()
    {
        // Act
        using HttpResponseMessage response = await _fixture.SendAsync(
            HttpMethod.Delete, "/v1/customers/abc", "customers.delete");

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _fixture.Store.Invocations.ShouldBeEmpty();
    }
}

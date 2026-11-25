using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using JacksonVeroneze.NET.Result;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NttBankApi.ApiTests.Support;
using NttBankApi.Application.Features.Customers.Common.Models;
using NttBankApi.Application.Features.Customers.GetCustomerById;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.Errors;
using Shouldly;
using Xunit;

namespace NttBankApi.ApiTests.Endpoints.Customers.v1;

public sealed class GetCustomerByIdEndpointTests : IDisposable
{
    private const string ReadScope = "customers.read";

    private readonly Mock<IGetCustomerByIdUseCase> _useCase = new();

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetCustomerByIdEndpointTests()
    {
        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddScoped(_ => _useCase.Object);
            });
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // CA-01
    [Fact]
    public async Task Get_Ca01InactiveCustomer_ReturnsOkWithAllFieldsAsync()
    {
        // Arrange
        SetupSuccess(CustomerStatus.Inactive);
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        JsonElement data = body.RootElement.GetProperty("data");
        data.GetProperty("id").GetInt32().ShouldBe(1);
        data.GetProperty("name").GetString().ShouldBe("Ana Teste");
        data.GetProperty("email").GetString().ShouldBe("ana@example.com");
        data.GetProperty("city").GetString().ShouldBe("Test City");
        data.GetProperty("state").GetString().ShouldBe("TS");
        data.GetProperty("joinDate").GetString().ShouldBe("2026-01-10");
        data.GetProperty("createdAt").GetString().ShouldBe("2026-01-15T10:30:00+00:00");
        data.GetProperty("gender").GetString().ShouldBe("Female");
        data.GetProperty("status").GetString().ShouldBe("Inactive");
    }

    // CA-02
    [Fact]
    public async Task Get_Ca02ActiveCustomer_ReturnsOkWithActiveStatusAsync()
    {
        // Arrange
        SetupSuccess(CustomerStatus.Active);
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("data").GetProperty("status")
            .GetString().ShouldBe("Active");
    }

    // CA-03
    [Fact]
    public async Task Get_Ca03UnknownId_ReturnsNotFoundProblemWithoutCodeAsync()
    {
        // Arrange
        SetupNotFound(999);
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/999", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        string content = await response.Content.ReadAsStringAsync();
        content.ShouldNotContain("Customer.NotFound");
        using JsonDocument body = JsonDocument.Parse(content);
        body.RootElement.GetProperty("title").GetString().ShouldBe("Resource Not Found");
        JsonElement errors = body.RootElement.GetProperty("errors");
        errors.EnumerateObject().ShouldHaveSingleItem().Name.ShouldBe("general");
        errors.GetProperty("general").EnumerateArray().ShouldHaveSingleItem();
    }

    // CA-04
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Get_Ca04ZeroOrNegativeId_CallsUseCaseAndReturnsNotFoundAsync(int id)
    {
        // Arrange
        SetupNotFound(id);
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(new Uri(
            string.Create(CultureInfo.InvariantCulture, $"/v1/customers/{id}"),
            UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _useCase.Verify(useCase => useCase.ExecuteAsync(
            new GetCustomerByIdRequest(id), It.IsAny<CancellationToken>()), Times.Once);
    }

    // CA-05
    [Theory]
    [InlineData("/v1/customers/abc")]
    [InlineData("/v1/customers/2147483648")]
    public async Task Get_Ca05IdOutsideRouteConstraint_ReturnsNotFoundAsync(string path)
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        VerifyUseCaseNotCalled();
    }

    // CA-06
    [Fact]
    public async Task Get_Ca06NoCredential_ReturnsUnauthorizedAsync()
    {
        // Arrange
        using HttpClient client = _factory.CreateClient();

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        VerifyUseCaseNotCalled();
    }

    // CA-07
    [Fact]
    public async Task Get_Ca07MissingReadScope_ReturnsForbiddenAsync()
    {
        // Arrange
        using HttpClient client = CreateClient("policy.read");

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/customers/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        VerifyUseCaseNotCalled();
    }

    // Cenário mínimo da skill create-endpoint: nome da rota nos metadados
    [Fact]
    public void Endpoints_GetCustomerById_HasRouteName()
    {
        // Arrange
        EndpointDataSource source = _factory.Services.GetRequiredService<EndpointDataSource>();

        // Act
        IEnumerable<string?> names = source.Endpoints.Select(
            endpoint => endpoint.Metadata.GetMetadata<IEndpointNameMetadata>()?.EndpointName);

        // Assert
        names.ShouldContain("GetCustomerById", StringComparer.Ordinal);
    }

    private HttpClient CreateClient(string scope)
    {
        HttpClient client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _baseFactory.CreateToken(scope));

        return client;
    }

    private void SetupSuccess(CustomerStatus status)
    {
        CustomerResponse customer = new(1, "Ana Teste", "ana@example.com", "Test City", "TS",
            new DateOnly(2026, 1, 10),
            new DateTimeOffset(2026, 1, 15, 10, 30, 0, TimeSpan.Zero),
            Gender.Female, status);

        _useCase
            .Setup(useCase => useCase.ExecuteAsync(
                new GetCustomerByIdRequest(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetCustomerByIdResponse>.WithSuccess(
                new GetCustomerByIdResponse { Data = customer }));
    }

    private void SetupNotFound(int id)
    {
        _useCase
            .Setup(useCase => useCase.ExecuteAsync(
                new GetCustomerByIdRequest(id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<GetCustomerByIdResponse>.FromNotFound(
                DomainErrors.CustomerError.NotFound));
    }

    private void VerifyUseCaseNotCalled()
    {
        _useCase.Verify(useCase => useCase.ExecuteAsync(
            It.IsAny<GetCustomerByIdRequest>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

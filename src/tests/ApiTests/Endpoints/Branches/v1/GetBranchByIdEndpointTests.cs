using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NttBankApi.ApiTests.Support;
using NttBankApi.Application.Features.Branches.Common.Models;
using NttBankApi.Application.Features.Branches.GetBranchById;
using NttBankApi.Domain.Errors;
using Shouldly;
using Xunit;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.ApiTests.Endpoints.Branches.v1;

public sealed class GetBranchByIdEndpointTests : IDisposable
{
    private const string ReadScope = "branches.read";

    private readonly Mock<IGetBranchByIdUseCase> _useCase = new(MockBehavior.Strict);

    private readonly ApiWebApplicationFactory _baseFactory = new();

    private readonly WebApplicationFactory<Program> _factory;

    public GetBranchByIdEndpointTests()
    {
        _factory = _baseFactory.WithWebHostBuilder(builder =>
        {
            // nenhum teste pode alcançar um banco real
            builder.UseSetting("Database:ConnectionString", "Host=database.invalid");

            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(_useCase.Object);
            });
        });
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // CA-02
    [Fact]
    public async Task Get_Ca02ExistingBranch_ReturnsAllFieldsAsync()
    {
        // Arrange
        SetupSuccess(new BranchResponse(
            1, "Central", "Recife", "PE",
            new DateOnly(2020, 1, 31), "TEST0000001"));

        // Act
        using JsonDocument body = await GetBodyAsync("/v1/branches/1");

        // Assert
        JsonElement data = body.RootElement.GetProperty("data");
        data.GetProperty("id").GetInt32().ShouldBe(1);
        data.GetProperty("branchName").GetString().ShouldBe("Central");
        data.GetProperty("city").GetString().ShouldBe("Recife");
        data.GetProperty("state").GetString().ShouldBe("PE");
        data.GetProperty("openedDate").GetString().ShouldBe("2020-01-31");
        data.GetProperty("ifscCode").GetString().ShouldBe("TEST0000001");
    }

    // CA-03
    [Fact]
    public async Task Get_Ca03OnlyId_OmitsEmptyFieldsAsync()
    {
        // Arrange
        SetupSuccess(new BranchResponse(1, null, null, null, null, null));

        // Act
        using JsonDocument body = await GetBodyAsync("/v1/branches/1");

        // Assert
        body.RootElement.GetProperty("data").EnumerateObject()
            .ShouldHaveSingleItem().Name.ShouldBe("id");
    }

    // CA-04
    [Fact]
    public async Task Get_Ca04UnknownBranch_ReturnsNotFoundAsync()
    {
        // Arrange
        Setup(Result.Result<GetBranchByIdResponse>
            .FromNotFound(DomainErrors.BranchError.NotFound));

        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/branches/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);

        using JsonDocument body = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("title").GetString()
            .ShouldBe("Resource Not Found");
    }

    // CA-05
    [Fact]
    public async Task Get_Ca05NonNumericId_ReturnsNotFoundAsync()
    {
        // Arrange
        using HttpClient client = CreateClient(ReadScope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/branches/abc", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        _useCase.VerifyNoOtherCalls();
    }

    // CA-06
    [Theory]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    [InlineData("accounts.read", HttpStatusCode.Forbidden)]
    public async Task Get_Ca06NoPermission_IsRejectedAsync(
        string? scope, HttpStatusCode expected)
    {
        // Arrange
        using HttpClient client = scope is null
            ? _factory.CreateClient()
            : CreateClient(scope);

        // Act
        using HttpResponseMessage response = await client.GetAsync(
            new Uri("/v1/branches/1", UriKind.Relative));

        // Assert
        response.StatusCode.ShouldBe(expected);
        _useCase.VerifyNoOtherCalls();
    }

    [Fact]
    public void Endpoint_Metadata_HasRouteName()
    {
        // Act
        IEnumerable<string> names = _factory.Services
            .GetRequiredService<EndpointDataSource>()
            .Endpoints
            .Select(endpoint => endpoint.Metadata
                .GetMetadata<IEndpointNameMetadata>()?.EndpointName)
            .OfType<string>();

        // Assert
        names.Contains("GetBranchById", StringComparer.Ordinal).ShouldBeTrue();
    }

    private void SetupSuccess(BranchResponse data)
    {
        Setup(Result.Result<GetBranchByIdResponse>
            .WithSuccess(new GetBranchByIdResponse { Data = data }));
    }

    private void Setup(Result.Result<GetBranchByIdResponse> result)
    {
        _useCase
            .Setup(useCase => useCase.ExecuteAsync(
                new GetBranchByIdRequest(1), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
    }

    private async Task<JsonDocument> GetBodyAsync(string path)
    {
        using HttpClient client = CreateClient(ReadScope);
        using HttpResponseMessage response = await client.GetAsync(
            new Uri(path, UriKind.Relative));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    private HttpClient CreateClient(string scope)
    {
        HttpClient client = _factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _baseFactory.CreateToken(scope));

        return client;
    }
}

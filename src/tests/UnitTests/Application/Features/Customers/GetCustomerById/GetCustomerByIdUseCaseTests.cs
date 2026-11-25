using System.Globalization;
using JacksonVeroneze.NET.Result;
using Mapster;
using MapsterMapper;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.Common.Mappers;
using NttBankApi.Application.Features.Customers.GetCustomerById;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Customers.GetCustomerById;

public sealed class GetCustomerByIdUseCaseTests
{
    private readonly Mock<ICustomerRepository> _repository = new();

    private readonly GetCustomerByIdUseCase _useCase;

    public GetCustomerByIdUseCaseTests()
    {
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };

        new CustomerResponseMapper().Register(config);
        new GetCustomerByIdMapper().Register(config);
        config.Compile();

        _useCase = new GetCustomerByIdUseCase(new Mapper(config), _repository.Object);
    }

    // CA-01
    [Fact]
    public async Task ExecuteAsync_Ca01InactiveCustomer_ReturnsAllMappedFieldsAsync()
    {
        // Arrange
        DateTimeOffset createdAt = DateTimeOffset.Parse(
            "2026-01-15T10:30:00+00:00", CultureInfo.InvariantCulture);

        Customer customer = Customer.Create("Ana Teste",
            Email.Create("ana@example.com").Value!, "Test City", "TS",
            new DateOnly(2026, 1, 10), Gender.Female, createdAt).Value!;

        _repository
            .Setup(repository => repository.GetByIdAsync(1, CancellationToken.None))
            .ReturnsAsync(customer);

        // Act
        Result<GetCustomerByIdResponse> result = await _useCase.ExecuteAsync(
            new GetCustomerByIdRequest(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Data!.Name.ShouldBe("Ana Teste");
        result.Value.Data.Email.ShouldBe("ana@example.com");
        result.Value.Data.City.ShouldBe("Test City");
        result.Value.Data.State.ShouldBe("TS");
        result.Value.Data.JoinDate.ShouldBe(new DateOnly(2026, 1, 10));
        result.Value.Data.CreatedAt.ShouldBe(createdAt);
        result.Value.Data.Gender.ShouldBe(Gender.Female);
        result.Value.Data.Status.ShouldBe(CustomerStatus.Inactive);
    }

    // CA-03
    [Fact]
    public async Task ExecuteAsync_Ca03UnknownId_ReturnsCustomerNotFoundAsync()
    {
        // Arrange
        _repository
            .Setup(repository => repository.GetByIdAsync(999, CancellationToken.None))
            .ReturnsAsync((Customer?)null);

        // Act
        Result<GetCustomerByIdResponse> result = await _useCase.ExecuteAsync(
            new GetCustomerByIdRequest(999), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
        result.FirstError!.Code.ShouldBe("Customer.NotFound");
    }

    // CA-04
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ExecuteAsync_Ca04ZeroOrNegativeId_QueriesPortAndReturnsNotFoundAsync(int id)
    {
        // Arrange
        _repository
            .Setup(repository => repository.GetByIdAsync(id, CancellationToken.None))
            .ReturnsAsync((Customer?)null);

        // Act
        Result<GetCustomerByIdResponse> result = await _useCase.ExecuteAsync(
            new GetCustomerByIdRequest(id), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
        _repository.Verify(
            repository => repository.GetByIdAsync(id, CancellationToken.None), Times.Once);
    }

    // Cenário mínimo da skill create-read-use-case: guard clause
    [Fact]
    public async Task ExecuteAsync_NullRequest_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        GetCustomerByIdRequest? request = null;

        // Act
        Func<Task> act = () => _useCase.ExecuteAsync(request!, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<ArgumentNullException>();
    }
}

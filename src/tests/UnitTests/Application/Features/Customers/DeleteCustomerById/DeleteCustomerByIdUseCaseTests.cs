using JacksonVeroneze.NET.Result;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Features.Customers.DeleteCustomerById;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Customers.DeleteCustomerById;

public sealed class DeleteCustomerByIdUseCaseTests
{
    private readonly Mock<ICustomerRepository> _repository = new();

    private readonly DeleteCustomerByIdUseCase _useCase;

    public DeleteCustomerByIdUseCaseTests()
    {
        _useCase = new DeleteCustomerByIdUseCase(_repository.Object);
    }

    // CA-01
    [Fact]
    public async Task ExecuteAsync_Ca01ExistingCustomer_ReturnsSuccessAsync()
    {
        // Arrange
        SetupExisting(1);
        _repository
            .Setup(repository => repository.DeleteByIdAsync(1, CancellationToken.None))
            .ReturnsAsync(true);

        // Act
        Result result = await _useCase.ExecuteAsync(
            new DeleteCustomerByIdRequest(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        _repository.Verify(
            repository => repository.DeleteByIdAsync(1, CancellationToken.None), Times.Once);
    }

    // CA-02
    [Fact]
    public async Task ExecuteAsync_Ca02UnknownId_ReturnsCustomerNotFoundAsync()
    {
        // Arrange
        _repository
            .Setup(repository => repository.GetByIdAsync(999, CancellationToken.None))
            .ReturnsAsync((Customer?)null);

        // Act
        Result result = await _useCase.ExecuteAsync(
            new DeleteCustomerByIdRequest(999), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
        result.FirstError!.Code.ShouldBe("Customer.NotFound");
        _repository.Verify(repository => repository.DeleteByIdAsync(
            It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // CA-03
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ExecuteAsync_Ca03ZeroOrNegativeId_QueriesPortAndReturnsNotFoundAsync(int id)
    {
        // Arrange
        _repository
            .Setup(repository => repository.GetByIdAsync(id, CancellationToken.None))
            .ReturnsAsync((Customer?)null);

        // Act
        Result result = await _useCase.ExecuteAsync(
            new DeleteCustomerByIdRequest(id), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
        _repository.Verify(
            repository => repository.GetByIdAsync(id, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_CustomerRemovedBeforeDelete_ReturnsCustomerNotFoundAsync()
    {
        // Arrange
        SetupExisting(1, deleted: false);

        // Act
        Result result = await _useCase.ExecuteAsync(
            new DeleteCustomerByIdRequest(1), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
    }

    // Cenário mínimo: guard clause
    [Fact]
    public async Task ExecuteAsync_NullRequest_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        DeleteCustomerByIdRequest? request = null;

        // Act
        Func<Task> act = () => _useCase.ExecuteAsync(request!, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<ArgumentNullException>();
    }

    private void SetupExisting(int id, bool deleted = true)
    {
        Customer customer = Customer.Create("Ana Teste",
            Email.Create("ana@example.com").Value!, "Test City", "TS",
            new DateOnly(2026, 1, 10), Gender.Female,
            DateTimeOffset.Parse("2026-01-15T10:30:00+00:00",
                System.Globalization.CultureInfo.InvariantCulture)).Value!;

        _repository
            .Setup(repository => repository.GetByIdAsync(id, CancellationToken.None))
            .ReturnsAsync(customer);

        _repository
            .Setup(repository => repository.DeleteByIdAsync(
                id, CancellationToken.None))
            .ReturnsAsync(deleted);
    }
}

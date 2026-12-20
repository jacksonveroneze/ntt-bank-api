using System.Globalization;
using JacksonVeroneze.NET.Pagination.Offset;
using JacksonVeroneze.NET.Result;
using Mapster;
using MapsterMapper;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Customers;
using NttBankApi.Application.Common.Mappers;
using NttBankApi.Application.Features.Customers.Common.Filters;
using NttBankApi.Application.Features.Customers.Common.Mappers;
using NttBankApi.Application.Features.Customers.Common.Models;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using NttBankApi.Domain.Customers;
using NttBankApi.Domain.Enums;
using NttBankApi.Domain.ValueObjects;
using Shouldly;
using Xunit;
using SortDirection = JacksonVeroneze.NET.Pagination.Enums.SortDirection;

namespace NttBankApi.UnitTests.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedUseCaseTests
{
    private static readonly DateTimeOffset CreatedAt = DateTimeOffset.Parse(
        "2026-01-15T10:30:00+00:00", CultureInfo.InvariantCulture);

    private readonly Mock<ICustomerRepository> _repository = new();

    private readonly TypeAdapterConfig _config = new()
    {
        RequireExplicitMapping = true,
        RequireDestinationMemberSource = true,
    };

    private readonly GetCustomersPagedUseCase _useCase;

    public GetCustomersPagedUseCaseTests()
    {
        new CustomerResponseMapper().Register(_config);
        new PageInfoResponseMapper().Register(_config);
        new GetCustomersPagedMapper().Register(_config);

        _useCase = new GetCustomersPagedUseCase(new Mapper(_config), _repository.Object);
    }

    // Cenário mínimo da skill create-read-use-case: configuração compila
    [Fact]
    public void Register_AllMappers_CompilesWithoutUnmappedMembers()
    {
        // Arrange
        TypeAdapterConfig config = _config;

        // Act
        Action act = () => config.Compile();

        // Assert
        act.ShouldNotThrow();
    }

    // CA-38
    [Fact]
    public async Task ExecuteAsync_Ca38PageWithItem_ReturnsAllMappedFieldsAsync()
    {
        // Arrange
        SetupPage(CreatePage([CreateCustomer()], 1));

        // Act
        Result<GetCustomersPagedResponse> result = await _useCase.ExecuteAsync(
            new GetCustomersPagedRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        CustomerResponse item = result.Value!.Data!.ShouldHaveSingleItem();
        item.Name.ShouldBe("Ana Teste");
        item.Email.ShouldBe("ana@example.com");
        item.City.ShouldBe("Test City");
        item.State.ShouldBe("TS");
        item.JoinDate.ShouldBe(new DateOnly(2026, 1, 10));
        item.CreatedAt.ShouldBe(CreatedAt);
        item.Gender.ShouldBe(Gender.Female);
        item.Status.ShouldBe(CustomerStatus.Inactive);
    }

    // CA-17
    [Fact]
    public async Task ExecuteAsync_Ca17PageWithItems_ReturnsPageInfoAsync()
    {
        // Arrange
        Page<Customer> page = CreatePage([CreateCustomer()], 41);
        SetupPage(page);

        // Act
        Result<GetCustomersPagedResponse> result = await _useCase.ExecuteAsync(
            new GetCustomersPagedRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Pagination.ShouldNotBeNull();
        result.Value.Pagination.Page.ShouldBe(1);
        result.Value.Pagination.PageSize.ShouldBe(20);
        result.Value.Pagination.TotalElements.ShouldBe(41);
        result.Value.Pagination.TotalPages.ShouldBe(page.PageInfo.TotalPages);
        result.Value.Pagination.IsFirstPage.ShouldBe(page.PageInfo.IsFirstPage);
        result.Value.Pagination.IsLastPage.ShouldBe(page.PageInfo.IsLastPage);
        result.Value.Pagination.HasNextPage.ShouldBe(page.PageInfo.HasNextPage);
        result.Value.Pagination.HasBackPage.ShouldBe(page.PageInfo.HasBackPage);
        result.Value.Pagination.NextPage.ShouldBe(page.PageInfo.NextPage);
        result.Value.Pagination.BackPage.ShouldBe(page.PageInfo.BackPage);
    }

    // CA-18
    [Fact]
    public async Task ExecuteAsync_Ca18EmptyPage_ReturnsSuccessWithEmptyDataAsync()
    {
        // Arrange
        SetupPage(CreatePage([], 0));

        // Act
        Result<GetCustomersPagedResponse> result = await _useCase.ExecuteAsync(
            new GetCustomersPagedRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Data.ShouldNotBeNull().ShouldBeEmpty();
        result.Value.Pagination!.TotalElements.ShouldBe(0);
    }

    // CA-17
    [Fact]
    public async Task ExecuteAsync_Ca17DefaultRequest_QueriesPortWithDefaultFilterAsync()
    {
        // Arrange
        SetupPage(CreatePage([], 0));

        // Act
        await _useCase.ExecuteAsync(
            new GetCustomersPagedRequest(), CancellationToken.None);

        // Assert
        _repository.Verify(repository => repository.GetPagedAsync(
            It.Is<CustomerPagedFilter>(filter =>
                filter.Gender == null &&
                filter.Status == null &&
                filter.Pagination!.Page == 1 &&
                filter.Pagination.PageSize == 20 &&
                filter.Pagination.OrderBy == "Id" &&
                filter.Pagination.Direction == SortDirection.Ascending),
            CancellationToken.None), Times.Once);
    }

    // Cenário mínimo da skill create-read-use-case: a porta recebe os valores do Request
    [Fact]
    public async Task ExecuteAsync_InformedRequest_QueriesPortWithRequestValuesAsync()
    {
        // Arrange
        SetupPage(CreatePage([], 0));
        GetCustomersPagedRequest request = new()
        {
            Page = 3,
            PageSize = 10,
            OrderBy = "name",
            Order = SortDirection.Descending,
            Gender = Gender.Female,
            Status = CustomerStatus.Active,
        };

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        _repository.Verify(repository => repository.GetPagedAsync(
            It.Is<CustomerPagedFilter>(filter =>
                filter.Gender == Gender.Female &&
                filter.Status == CustomerStatus.Active &&
                filter.Pagination!.Page == 3 &&
                filter.Pagination.PageSize == 10 &&
                filter.Pagination.OrderBy == "name" &&
                filter.Pagination.Direction == SortDirection.Descending),
            CancellationToken.None), Times.Once);
    }

    // Cenário mínimo da skill create-read-use-case: guard clause
    [Fact]
    public async Task ExecuteAsync_NullRequest_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        GetCustomersPagedRequest? request = null;

        // Act
        Func<Task> act = () => _useCase.ExecuteAsync(request!, CancellationToken.None);

        // Assert
        await act.ShouldThrowAsync<ArgumentNullException>();
    }

    private static Customer CreateCustomer()
    {
        return Customer.Create("Ana Teste",
            Email.Create("ana@example.com").Value!, "Test City", "TS",
            new DateOnly(2026, 1, 10), Gender.Female, CreatedAt).Value!;
    }

    private static Page<Customer> CreatePage(Customer[] customers, int totalElements)
    {
        return new Page<Customer>(customers, new PageInfo(1, 20, totalElements));
    }

    private void SetupPage(Page<Customer> page)
    {
        _repository
            .Setup(repository => repository.GetPagedAsync(
                It.IsAny<CustomerPagedFilter>(), CancellationToken.None))
            .ReturnsAsync(page);
    }
}

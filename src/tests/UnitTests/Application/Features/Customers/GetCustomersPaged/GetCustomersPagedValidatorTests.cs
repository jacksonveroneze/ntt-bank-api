using FluentValidation.Results;
using NttBankApi.Application.Features.Customers.GetCustomersPaged;
using NttBankApi.Domain.Enums;
using Shouldly;
using Xunit;
using SortDirection = JacksonVeroneze.NET.Pagination.Enums.SortDirection;

namespace NttBankApi.UnitTests.Application.Features.Customers.GetCustomersPaged;

public sealed class GetCustomersPagedValidatorTests
{
    private readonly GetCustomersPagedValidator _validator = new();

    // Cenário mínimo da skill create-read-use-case: Request default é válido
    [Fact]
    public void Validate_DefaultRequest_IsValid()
    {
        // Arrange
        GetCustomersPagedRequest request = new();

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    // CA-19
    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 100)]
    [InlineData(1000000, 20)]
    public void Validate_Ca19PaginationAtLimits_IsValid(int page, int pageSize)
    {
        // Arrange
        GetCustomersPagedRequest request = new() { Page = page, PageSize = pageSize };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    // CA-21
    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_Ca21PageBelowMinimum_IsInvalid(int? page)
    {
        // Arrange
        GetCustomersPagedRequest request = new() { Page = page };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-21
    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Validate_Ca21PageSizeOutOfRange_IsInvalid(int? pageSize)
    {
        // Arrange
        GetCustomersPagedRequest request = new() { PageSize = pageSize };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-22
    [Theory]
    [InlineData("email")]
    [InlineData("")]
    public void Validate_Ca22OrderByOutsideList_IsInvalid(string orderBy)
    {
        // Arrange
        GetCustomersPagedRequest request = new() { OrderBy = orderBy };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-23
    [Fact]
    public void Validate_Ca23GenderOutsideEnum_IsInvalid()
    {
        // Arrange
        GetCustomersPagedRequest request = new() { Gender = (Gender)99 };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-23
    [Fact]
    public void Validate_Ca23StatusOutsideEnum_IsInvalid()
    {
        // Arrange
        GetCustomersPagedRequest request = new() { Status = (CustomerStatus)99 };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-23
    [Fact]
    public void Validate_Ca23OrderOutsideEnum_IsInvalid()
    {
        // Arrange
        GetCustomersPagedRequest request = new() { Order = (SortDirection)5 };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeFalse();
    }

    // CA-34
    [Theory]
    [InlineData("id")]
    [InlineData("NAME")]
    [InlineData("createdat")]
    public void Validate_Ca34OrderByInOtherCase_IsValid(string orderBy)
    {
        // Arrange
        GetCustomersPagedRequest request = new() { OrderBy = orderBy };

        // Act
        ValidationResult result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }
}

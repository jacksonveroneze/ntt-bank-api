using NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Transactions.GetCardTransactionsPaged;

public sealed class GetCardTransactionsPagedValidatorTests
{
    private readonly GetCardTransactionsPagedValidator _validator = new();

    [Fact]
    public void Validate_DefaultRequest_IsValid()
    {
        // Arrange
        GetCardTransactionsPagedRequest request = new();

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.IsValid.ShouldBeTrue();
    }

    // CA-09
    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    public void Validate_InvalidPage_IsInvalid(int? page)
    {
        // Arrange
        GetCardTransactionsPagedRequest request = new() { Page = page };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.Errors.ShouldHaveSingleItem()
            .PropertyName.ShouldBe(nameof(GetCardTransactionsPagedRequest.Page));
    }

    // CA-09
    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(101)]
    public void Validate_PageSizeOutOfRange_IsInvalid(int? pageSize)
    {
        // Arrange
        GetCardTransactionsPagedRequest request = new() { PageSize = pageSize };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.Errors.ShouldHaveSingleItem()
            .PropertyName.ShouldBe(nameof(GetCardTransactionsPagedRequest.PageSize));
    }

    // CA-09
    [Fact]
    public void Validate_FromAfterTo_IsInvalid()
    {
        // Arrange
        GetCardTransactionsPagedRequest request = new()
        {
            FromDate = new DateOnly(2026, 1, 2),
            ToDate = new DateOnly(2026, 1, 1),
        };

        // Act
        var result = _validator.Validate(request);

        // Assert
        result.Errors.ShouldHaveSingleItem()
            .PropertyName.ShouldBe(nameof(GetCardTransactionsPagedRequest.ToDate));
    }
}

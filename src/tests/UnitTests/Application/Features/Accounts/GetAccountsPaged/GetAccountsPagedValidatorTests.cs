using NttBankApi.Application.Features.Accounts.GetAccountsPaged;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Accounts.GetAccountsPaged;

public sealed class GetAccountsPagedValidatorTests
{
    private readonly GetAccountsPagedValidator _validator = new();

    [Fact]
    public void Validate_Defaults_IsValid()
    {
        // Act
        bool isValid = _validator.Validate(new GetAccountsPagedRequest()).IsValid;

        // Assert
        isValid.ShouldBeTrue();
    }

    // CA-04
    [Fact]
    public void Validate_Ca04BlankFilter_IsInvalid()
    {
        // Act
        bool isValid = _validator
            .Validate(new GetAccountsPagedRequest { CustomerId = " " }).IsValid;

        // Assert
        isValid.ShouldBeFalse();
    }
}

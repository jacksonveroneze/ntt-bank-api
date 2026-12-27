using Mapster;
using MapsterMapper;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Accounts;
using NttBankApi.Application.Features.Accounts.Common.Mappers;
using NttBankApi.Application.Features.Accounts.GetAccountById;
using NttBankApi.Domain.Accounts;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Accounts.GetAccountById;

public sealed class GetAccountByIdUseCaseTests
{
    private readonly Mock<IAccountRepository> _repository = new();

    [Fact]
    public async Task ExecuteAsync_ExistingAccount_ReturnsDataAsync()
    {
        // Arrange
        _repository.Setup(repository => repository
                .GetByIdAsync("A1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Account.Create("A1", null, null, null, null).Value);

        // Act
        var result = await CreateUseCase()
            .ExecuteAsync(new("A1"), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBeNull().Data.ShouldNotBeNull().Id.ShouldBe("A1");
    }

    [Fact]
    public async Task ExecuteAsync_UnknownAccount_ReturnsNotFoundAsync()
    {
        // Act
        var result = await CreateUseCase()
            .ExecuteAsync(new("none"), CancellationToken.None);

        // Assert
        result.IsFailure.ShouldBeTrue();
        result.Type.ShouldBe(JacksonVeroneze.NET.Result.ResultType.NotFound);
    }

    private GetAccountByIdUseCase CreateUseCase()
    {
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };
        config.Apply(new AccountResponseMapper(), new GetAccountByIdMapper());
        config.Compile();

        return new GetAccountByIdUseCase(new Mapper(config), _repository.Object);
    }
}

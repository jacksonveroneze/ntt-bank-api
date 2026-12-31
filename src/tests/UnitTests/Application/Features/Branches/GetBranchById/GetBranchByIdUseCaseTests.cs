using JacksonVeroneze.NET.Result;
using Mapster;
using MapsterMapper;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Branches;
using NttBankApi.Application.Features.Branches.Common.Mappers;
using NttBankApi.Application.Features.Branches.Common.Models;
using NttBankApi.Application.Features.Branches.GetBranchById;
using NttBankApi.Domain.Branches;
using NttBankApi.Domain.Errors;
using Shouldly;
using Xunit;

namespace NttBankApi.UnitTests.Application.Features.Branches.GetBranchById;

public sealed class GetBranchByIdUseCaseTests
{
    private readonly Mock<IBranchRepository> _repository = new(MockBehavior.Strict);

    // CA-02
    [Fact]
    public async Task ExecuteAsync_Ca02ExistingBranch_ReturnsAllFieldsAsync()
    {
        // Arrange
        Branch branch = new Branch
        {
            Id = 1,
            BranchName = "Central",
            City = "Recife",
            State = "PE",
            OpenedDate = new DateOnly(2020, 1, 31),
            IfscCode = "TEST0000001",
        };

        SetupRepository(branch);

        // Act
        Result<GetBranchByIdResponse> result = await CreateUseCase()
            .ExecuteAsync(new GetBranchByIdRequest(1), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value!.Data.ShouldBe(new BranchResponse(
            1, "Central", "Recife", "PE",
            new DateOnly(2020, 1, 31), "TEST0000001"));
    }

    // CA-03
    [Fact]
    public async Task ExecuteAsync_Ca03OnlyId_ReturnsNullFieldsAsync()
    {
        // Arrange
        Branch branch = new() { Id = 1 };

        SetupRepository(branch);

        // Act
        Result<GetBranchByIdResponse> result = await CreateUseCase()
            .ExecuteAsync(new GetBranchByIdRequest(1), CancellationToken.None);

        // Assert
        result.Value!.Data.ShouldBe(
            new BranchResponse(1, null, null, null, null, null));
    }

    // CA-04
    [Fact]
    public async Task ExecuteAsync_Ca04UnknownBranch_ReturnsNotFoundAsync()
    {
        // Arrange
        SetupRepository(null);

        // Act
        Result<GetBranchByIdResponse> result = await CreateUseCase()
            .ExecuteAsync(new GetBranchByIdRequest(1), CancellationToken.None);

        // Assert
        result.Type.ShouldBe(ResultType.NotFound);
        result.FirstError.ShouldNotBeNull().Code.ShouldBe(DomainErrors.BranchError.NotFound.Code);
    }

    [Fact]
    public async Task ExecuteAsync_NullRequest_ThrowsAsync()
    {
        // Arrange
        GetBranchByIdUseCase useCase = CreateUseCase();

        // Act
        Task ActAsync()
        {
            return useCase.ExecuteAsync(null!, CancellationToken.None);
        }

        // Assert
        await Should.ThrowAsync<ArgumentNullException>(ActAsync);
    }

    private void SetupRepository(Branch? branch)
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(branch);
    }

    private GetBranchByIdUseCase CreateUseCase()
    {
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };

        new BranchResponseMapper().Register(config);
        new GetBranchByIdMapper().Register(config);
        config.Compile();

        return new GetBranchByIdUseCase(new Mapper(config), _repository.Object);
    }
}

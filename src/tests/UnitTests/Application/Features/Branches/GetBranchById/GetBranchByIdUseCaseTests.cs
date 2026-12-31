using System.Reflection;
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
        Branch branch = Branch.Create(
            "Central", "Recife", "PE",
            new DateOnly(2020, 1, 31), "TEST0000001").Value!;

        SetupRepository(WithId(branch, 1));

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
        Branch branch = Branch.Create(null, null, null, null, null).Value!;

        SetupRepository(WithId(branch, 1));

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

    // o id vem do banco: não há como informá-lo pela factory
    private static Branch WithId(Branch branch, int id)
    {
        FieldInfo field = typeof(Branch)
            .GetField("<Id>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic)
            .ShouldNotBeNull();

        field.SetValue(branch, id);

        return branch;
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

using JacksonVeroneze.NET.Pagination.Offset;
using Mapster;
using MapsterMapper;
using Moq;
using NttBankApi.Application.Abstractions.Repositories.Cards;
using NttBankApi.Application.Abstractions.Repositories.Transactions;
using NttBankApi.Application.Common.Mappers;
using NttBankApi.Application.Features.Transactions.Common.Filters;
using NttBankApi.Application.Features.Transactions.Common.Mappers;
using NttBankApi.Application.Features.Transactions.GetCardTransactionsPaged;
using NttBankApi.Domain.Cards;
using NttBankApi.Domain.Errors;
using NttBankApi.Domain.Transactions;
using Shouldly;
using Xunit;
using ResultType = JacksonVeroneze.NET.Result.ResultType;

namespace NttBankApi.UnitTests.Application.Features.Transactions.GetCardTransactionsPaged;

public sealed class GetCardTransactionsPagedUseCaseTests
{
    private const int CardId = 1;

    private readonly Mock<ICardRepository> _cardRepository = new(MockBehavior.Strict);

    private readonly Mock<ICardTransactionsRepository> _transactionsRepository =
        new(MockBehavior.Strict);

    private readonly TypeAdapterConfig _config = CreateConfig();

    // CA-01
    [Fact]
    public async Task ExecuteAsync_PageWithItems_ReturnsMappedDataAndPaginationAsync()
    {
        // Arrange
        SetupCard(NewCard());
        SetupPage([NewTransaction()], total: 1);

        // Act
        var result = await CreateUseCase()
            .ExecuteAsync(NewRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var response = result.Value.ShouldNotBeNull();
        response.Data.ShouldNotBeNull().ShouldHaveSingleItem().Id.ShouldBe(7);
        var pagination = response.Pagination.ShouldNotBeNull();
        pagination.Page.ShouldBe(1);
        pagination.PageSize.ShouldBe(20);
        pagination.TotalElements.ShouldBe(1);
    }

    // CA-03
    [Fact]
    public async Task ExecuteAsync_EmptyPage_ReturnsSuccessWithEmptyDataAsync()
    {
        // Arrange
        SetupCard(NewCard());
        SetupPage([], total: 0);

        // Act
        var result = await CreateUseCase()
            .ExecuteAsync(NewRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        var response = result.Value.ShouldNotBeNull();
        response.Data.ShouldNotBeNull().ShouldBeEmpty();
        response.Pagination.ShouldNotBeNull().TotalElements.ShouldBe(0);
    }

    // CA-06
    [Fact]
    public async Task ExecuteAsync_UnknownCard_ReturnsNotFoundAsync()
    {
        // Arrange
        SetupCard(null);

        // Act
        var result = await CreateUseCase()
            .ExecuteAsync(NewRequest(), CancellationToken.None);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Type.ShouldBe(ResultType.NotFound);
        result.FirstError.ShouldNotBeNull().Code.ShouldBe(DomainErrors.CardError.NotFound.Code);
        _transactionsRepository.Invocations.ShouldBeEmpty();
    }

    // CA-04, CA-08
    [Fact]
    public async Task ExecuteAsync_FiltersAndPage_PassesThemToRepositoryAsync()
    {
        // Arrange
        SetupCard(NewCard());
        SetupPage([], total: 0);

        GetCardTransactionsPagedRequest request = new()
        {
            CardId = CardId,
            FromDate = new DateOnly(2026, 1, 1),
            ToDate = new DateOnly(2026, 1, 31),
            Page = 2,
            PageSize = 5,
        };

        // Act
        await CreateUseCase().ExecuteAsync(request, CancellationToken.None);

        // Assert
        _transactionsRepository.Verify(
            repository => repository.GetPagedAsync(
                It.Is<CardTransactionsPagedFilter>(filter =>
                    filter.CardId == CardId
                    && filter.FromDate == request.FromDate
                    && filter.ToDate == request.ToDate
                    && filter.Pagination != null
                    && filter.Pagination.Page == 2
                    && filter.Pagination.PageSize == 5
                    && filter.Pagination.OrderBy == request.OrderBy
                    && filter.Pagination.Direction == request.Order),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_NullRequest_ThrowsArgumentNullExceptionAsync()
    {
        // Arrange
        GetCardTransactionsPagedUseCase useCase = CreateUseCase();

        // Act
        Task ActAsync()
        {
            return useCase.ExecuteAsync(null!, CancellationToken.None);
        }

        // Assert
        await Should.ThrowAsync<ArgumentNullException>(ActAsync);
    }

    private static TypeAdapterConfig CreateConfig()
    {
        TypeAdapterConfig config = new()
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };

        config.Apply(
            new GetCardTransactionsPagedMapper(),
            new CardTransactionsResponseMapper(),
            new PageInfoResponseMapper());

        config.Compile();

        return config;
    }

    private static Card NewCard()
    {
        return new Card
        {
            Id = CardId,
            CustomerId = 3,
            AccountId = 1,
            CardType = "credit",
            IssueDate = new DateOnly(2020, 1, 31),
            ExpiryDate = new DateOnly(2030, 1, 31),
            CreditLimit = 10.50m,
            Status = "active",
        };
    }

    private static CardTransactions NewTransaction()
    {
        return new CardTransactions
        {
            Id = 7,
            CardId = CardId,
            TxnDate = new DateOnly(2026, 1, 31),
            MerchantCategory = "grocery",
            Amount = 10.50m,
            IsFraud = 1,
        };
    }

    private static GetCardTransactionsPagedRequest NewRequest()
    {
        return new GetCardTransactionsPagedRequest { CardId = CardId };
    }

    private GetCardTransactionsPagedUseCase CreateUseCase()
    {
        return new GetCardTransactionsPagedUseCase(
            new Mapper(_config), _cardRepository.Object, _transactionsRepository.Object);
    }

    private void SetupCard(Card? card)
    {
        _cardRepository
            .Setup(repository => repository.GetByIdAsync(
                CardId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(card);
    }

    private void SetupPage(List<CardTransactions> data, int total)
    {
        _transactionsRepository
            .Setup(repository => repository.GetPagedAsync(
                It.IsAny<CardTransactionsPagedFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Page<CardTransactions>(data, new PageInfo(1, 20, total)));
    }
}

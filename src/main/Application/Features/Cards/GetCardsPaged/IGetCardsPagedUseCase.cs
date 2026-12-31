using NttBankApi.Application.Abstractions.UseCases;
using Result = JacksonVeroneze.NET.Result;

namespace NttBankApi.Application.Features.Cards.GetCardsPaged;

public interface IGetCardsPagedUseCase :
    IUseCase<GetCardsPagedRequest, Result.Result<GetCardsPagedResponse>>;

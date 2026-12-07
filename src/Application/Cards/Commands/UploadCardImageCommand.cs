using Domain.Cards;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Cards.Exceptions;
using Domain.Cards;
using LanguageExt;
using MediatR;

namespace Application.Cards.Commands;

public record UploadCardImageCommand : IRequest<Either<CardException, CardImage>>
{
    public required Guid CardId { get; init; }
    public required string FileName { get; init; }
    public required long FileSize { get; init; }
    public required Stream? FileStream { get; init; }
}

public class UploadCardImageCommandHandler(
    ICardRepository cardRepository,
    ICardQueries queries) : IRequestHandler<UploadCardImageCommand, Either<CardException, CardImage>>
{
    public async Task<Either<CardException, CardImage>> Handle(UploadCardImageCommand request, CancellationToken cancellationToken)
    {
        var cardId = new CardId(request.CardId);
        var cardOption = await queries.GetById(cardId, cancellationToken);

        return await cardOption.MatchAsync(
            async card =>
            {
                try
                {
                    var fileName = Path.GetFileName(request.FileName.Replace('\\', '/'));
                    var image = CardImage.New(CardImageId.New(), fileName, cardId);
                    return await cardRepository.UploadImageForCard(image, request.FileStream!, cancellationToken);
                }
                catch (Exception exception)
                {
                    return new CardUnhandledException(cardId, exception);
                }
            },
            () => Task.FromResult<Either<CardException, CardImage>>(new CardNotFoundException(cardId)));
    }
}
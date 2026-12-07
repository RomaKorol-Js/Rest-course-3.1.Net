using System.ComponentModel.DataAnnotations;
using Domain.Cards;

namespace Api.Dtos;

public record CardDto(
    Guid Id, string Name, string Description, int Attack, int Health, int Cost, string CardDeckType){
    public static CardDto FromDomainModel(Card card) 
    => new(card.Id.Value, card.Name, card.Description, card.Attack, card.Health, card.Cost, card.CardDeckType.Value);
}
public record CreateCardDto(string Name, string Description, int Attack, int Health, int Cost, string CardDeckType = CardDeckTypeTypesValue.CommonDeck);

public record UpdateCardDto(string Name, string Description, int Attack, int Health, int Cost, string CardDeckType = CardDeckTypeTypesValue.CommonDeck);

public record CardImageDto(Guid Id, Guid CardId, string FileName, string FilePath)
{
    public static CardImageDto FromDomainModel(CardImage image)
        => new(image.Id.Value, image.MainId.Value, image.FileName, image.FilePath);
}

public record CardWithoutImageDto(Guid Id,string Name,string Description,int Cost,int Attack,int Health,CardDeckType CardDeckType,DateTime CreatedAt,CardImageDto? Image);
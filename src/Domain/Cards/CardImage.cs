namespace Domain.Cards;

public class CardImage
{
    public CardImageId Id { get; }
    public string FileName { get; }

    public string FilePath => $"images/cards/{FileName}.png";

    private CardImage(CardImageId id, string fileName) {
            Id = id;
            FileName = fileName;
        }
    public static CardImage New(CardImageId id, string fileName) => new(id, fileName);
}


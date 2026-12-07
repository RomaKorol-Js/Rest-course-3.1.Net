namespace Domain.Cards;

public class CardImage
{
    public CardImageId Id { get; private set; }
    public string FileName { get; private set; }
    public CardId MainId { get; private set; }
    public Card? Main { get; private set; }

    public string FilePath => $"images/cards/{FileName}.png";

    private CardImage(CardImageId id, string fileName, CardId mainId)
    {
        Id = id;
        FileName = fileName;
        MainId = mainId;
    }

    public static CardImage New(CardImageId id, string fileName, CardId mainId)
        => new(id, fileName, mainId);

    public void Rename(string fileName) => FileName = fileName;
}


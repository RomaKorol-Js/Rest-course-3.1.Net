namespace Domain.Cards;

public class Card
{
    public CardId Id { get; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Attack { get; private set; }
    public int Cost { get; private set; }
    public int Health { get; private set; }
    public DateTime CreatedAt { get; }

    public CardDeckType CardDeckType { get; private set; }

    private Card(CardId id,string name,string description,int cost,int attack,int health,CardDeckType cardDeckType,DateTime createdAt)
    {
        (Id, Name, Description, Cost, Attack, Health, CreatedAt) = (id, name, description, cost, attack, health, createdAt);
        CardDeckType = cardDeckType;
    }

    public static Card New(CardId id,string name,string description,int cost,int attack,int health,CardDeckType cardDeckType)
        => new(id, name, description, cost, attack, health, cardDeckType, DateTime.UtcNow);

    public void UpdateDetails(string name,string description,int cost,int attack,int health,CardDeckType cardDeckType)
    {
        (Name, Description, Cost, Attack, Health) =
            (name, description, cost, attack, health);
        CardDeckType = cardDeckType;
    }
}
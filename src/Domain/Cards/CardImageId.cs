namespace Domain.Cards;

public record CardImageId(Guid Value)
{
    public static CardImageId Empty() => new(Guid.Empty);
    public static CardImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
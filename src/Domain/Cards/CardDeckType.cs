using Domain.Common;

namespace Domain.Cards;

public static class CardDeckTypeTypesValue
{
    public const string CommonDeck = "Common deck";
    public const string MagicDeck = "Magic deck";
    public const string RandomDeck = "Random deck";
    public const string FunDeck = "Fun deck";
    public const string CustomeDeck = "Custom deck";
}

public class CardDeckType : ValueObject
{
    public string Value { get; }

    private CardDeckType(string type) => Value = type;

    public static CardDeckType From(string value)
    {
        var type = new CardDeckType(value);

        if (!AllowTypes.Contains(type))
        {
            throw new ArgumentException($"Invalid card type: {type}");

        }
        return type;
    }
    public static CardDeckType CommonDeck => new(CardDeckTypeTypesValue.CommonDeck);
    public static CardDeckType MagicDeck => new(CardDeckTypeTypesValue.MagicDeck);
    public static CardDeckType RandomDeck => new(CardDeckTypeTypesValue.RandomDeck);
    public static CardDeckType FunDeck => new(CardDeckTypeTypesValue.FunDeck);
    public static CardDeckType CustomeDeck => new(CardDeckTypeTypesValue.CustomeDeck);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public static IEnumerable<CardDeckType> AllowTypes
    {
        get {
            yield return CommonDeck;
            yield return MagicDeck;
            yield return RandomDeck;
            yield return FunDeck;
            yield return CustomeDeck;
        }
    }
}
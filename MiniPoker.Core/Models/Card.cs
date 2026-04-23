namespace MiniPoker.Core.Models;

/// <summary>
/// Represents a card suit.
/// </summary>
public enum Suit
{
    Hearts,
    Diamonds,
    Clubs,
    Spades
}

/// <summary>
/// Represents a card rank (2-14, where 11=Jack, 12=Queen, 13=King, 14=Ace).
/// </summary>
public enum Rank
{
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13,
    Ace = 14
}

/// <summary>
/// Represents a single playing card.
/// </summary>
public record Card(Rank Rank, Suit Suit)
{
    public override string ToString()
    {
        string rankStr = Rank switch
        {
            Rank.Ace => "A",
            Rank.King => "K",
            Rank.Queen => "Q",
            Rank.Jack => "J",
            Rank.Ten => "10",
            _ => ((int)Rank).ToString()
        };

        string suitStr = Suit switch
        {
            Suit.Hearts => "♥",
            Suit.Diamonds => "♦",
            Suit.Clubs => "♣",
            Suit.Spades => "♠",
            _ => "?"
        };

        return $"{rankStr}{suitStr}";
    }
}

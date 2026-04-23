namespace MiniPoker.Core.Models;

/// <summary>
/// Poker hand rankings from lowest to highest.
/// </summary>
public enum HandRank
{
    HighCard = 0,
    OnePair = 1,
    TwoPair = 2,
    ThreeOfAKind = 3,
    Straight = 4,
    Flush = 5,
    FullHouse = 6,
    FourOfAKind = 7,
    StraightFlush = 8,
    RoyalFlush = 9
}

/// <summary>
/// Result of evaluating a poker hand.
/// </summary>
public record HandEvaluation(HandRank Rank, List<int> Kickers, string Description)
    : IComparable<HandEvaluation>
{
    public int CompareTo(HandEvaluation? other)
    {
        if (other is null) return 1;

        int rankComparison = Rank.CompareTo(other.Rank);
        if (rankComparison != 0) return rankComparison;

        // Compare kickers
        for (int i = 0; i < Math.Min(Kickers.Count, other.Kickers.Count); i++)
        {
            int kickerComparison = Kickers[i].CompareTo(other.Kickers[i]);
            if (kickerComparison != 0) return kickerComparison;
        }

        return 0;
    }

    public static bool operator >(HandEvaluation left, HandEvaluation right) => left.CompareTo(right) > 0;
    public static bool operator <(HandEvaluation left, HandEvaluation right) => left.CompareTo(right) < 0;
    public static bool operator >=(HandEvaluation left, HandEvaluation right) => left.CompareTo(right) >= 0;
    public static bool operator <=(HandEvaluation left, HandEvaluation right) => left.CompareTo(right) <= 0;

    public string GetFriendlyName() => Rank switch
    {
        HandRank.RoyalFlush => "Royal Flush",
        HandRank.StraightFlush => "Straight Flush",
        HandRank.FourOfAKind => "Four of a Kind",
        HandRank.FullHouse => "Full House",
        HandRank.Flush => "Flush",
        HandRank.Straight => "Straight",
        HandRank.ThreeOfAKind => "Three of a Kind",
        HandRank.TwoPair => "Two Pair",
        HandRank.OnePair => "One Pair",
        HandRank.HighCard => "High Card",
        _ => "Unknown"
    };
}

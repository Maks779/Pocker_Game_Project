using MiniPoker.Core.Models;

namespace MiniPoker.Core.Poker;

/// <summary>
/// Evaluates poker hands and determines winners.
/// Supports 5-card and 7-card (Texas Hold'em) evaluation.
/// </summary>
public static class HandEvaluator
{
    /// <summary>
    /// Evaluates the best 5-card hand from available cards (hole cards + community cards).
    /// </summary>
    public static HandEvaluation Evaluate(List<Card> cards)
    {
        if (cards.Count < 5)
            throw new ArgumentException("Need at least 5 cards to evaluate a hand.");

        if (cards.Count == 5)
            return EvaluateFiveCards(cards);

        // For 6 or 7 cards, find the best 5-card combination
        HandEvaluation? best = null;
        var combinations = GetCombinations(cards, 5);

        foreach (var combo in combinations)
        {
            var eval = EvaluateFiveCards(combo);
            if (best is null || eval > best)
                best = eval;
        }

        return best!;
    }

    private static HandEvaluation EvaluateFiveCards(List<Card> cards)
    {
        var sorted = cards.OrderByDescending(c => (int)c.Rank).ToList();
        var ranks = sorted.Select(c => (int)c.Rank).ToList();

        bool isFlush = sorted.All(c => c.Suit == sorted[0].Suit);
        bool isStraight = IsStraight(ranks, out int straightHigh);

        // Check for Ace-low straight (A-2-3-4-5)
        if (!isStraight && ranks.Contains(14) && ranks.Contains(2) && ranks.Contains(3) && ranks.Contains(4) && ranks.Contains(5))
        {
            isStraight = true;
            straightHigh = 5; // 5-high straight
        }

        var groups = sorted
            .GroupBy(c => c.Rank)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => (int)g.Key)
            .ToList();

        int[] groupCounts = groups.Select(g => g.Count()).ToArray();

        // Royal Flush
        if (isFlush && isStraight && straightHigh == 14)
            return new HandEvaluation(HandRank.RoyalFlush, [14], "Royal Flush");

        // Straight Flush
        if (isFlush && isStraight)
            return new HandEvaluation(HandRank.StraightFlush, [straightHigh], $"Straight Flush, {(Rank)straightHigh} high");

        // Four of a Kind
        if (groupCounts.Length >= 1 && groupCounts[0] == 4)
        {
            int quadRank = (int)groups[0].Key;
            int kicker = groups.Where(g => g.Count() != 4).Select(g => (int)g.Key).FirstOrDefault();
            return new HandEvaluation(HandRank.FourOfAKind, [quadRank, kicker], $"Four of a Kind, {groups[0].Key}s");
        }

        // Full House
        if (groupCounts.Length >= 2 && groupCounts[0] == 3 && groupCounts[1] == 2)
        {
            int tripleRank = (int)groups[0].Key;
            int pairRank = (int)groups[1].Key;
            return new HandEvaluation(HandRank.FullHouse, [tripleRank, pairRank], $"Full House, {groups[0].Key}s over {groups[1].Key}s");
        }

        // Flush
        if (isFlush)
            return new HandEvaluation(HandRank.Flush, ranks, $"Flush, {sorted[0].Rank} high");

        // Straight
        if (isStraight)
            return new HandEvaluation(HandRank.Straight, [straightHigh], $"Straight, {(Rank)straightHigh} high");

        // Three of a Kind
        if (groupCounts.Length >= 1 && groupCounts[0] == 3)
        {
            int tripleRank = (int)groups[0].Key;
            var kickers = groups.Where(g => g.Count() == 1).Select(g => (int)g.Key).Take(2).ToList();
            return new HandEvaluation(HandRank.ThreeOfAKind, [tripleRank, .. kickers], $"Three of a Kind, {groups[0].Key}s");
        }

        // Two Pair
        if (groupCounts.Length >= 2 && groupCounts[0] == 2 && groupCounts[1] == 2)
        {
            int highPair = Math.Max((int)groups[0].Key, (int)groups[1].Key);
            int lowPair = Math.Min((int)groups[0].Key, (int)groups[1].Key);
            int kicker = groups.Where(g => g.Count() == 1).Select(g => (int)g.Key).FirstOrDefault();
            return new HandEvaluation(HandRank.TwoPair, [highPair, lowPair, kicker], $"Two Pair, {(Rank)highPair}s and {(Rank)lowPair}s");
        }

        // One Pair
        if (groupCounts.Length >= 1 && groupCounts[0] == 2)
        {
            int pairRank = (int)groups[0].Key;
            var kickers = groups.Where(g => g.Count() == 1).Select(g => (int)g.Key).Take(3).ToList();
            return new HandEvaluation(HandRank.OnePair, [pairRank, .. kickers], $"One Pair, {groups[0].Key}s");
        }

        // High Card
        return new HandEvaluation(HandRank.HighCard, ranks, $"High Card, {sorted[0].Rank}");
    }

    private static bool IsStraight(List<int> sortedRanks, out int highCard)
    {
        highCard = sortedRanks[0];
        for (int i = 1; i < sortedRanks.Count; i++)
        {
            if (sortedRanks[i] != sortedRanks[i - 1] - 1)
            {
                highCard = 0;
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Gets all combinations of a specific size from a list.
    /// </summary>
    private static List<List<Card>> GetCombinations(List<Card> cards, int size)
    {
        var result = new List<List<Card>>();
        GetCombinationsHelper(cards, size, 0, [], result);
        return result;
    }

    private static void GetCombinationsHelper(List<Card> cards, int size, int start, List<Card> current, List<List<Card>> result)
    {
        if (current.Count == size)
        {
            result.Add(new List<Card>(current));
            return;
        }

        for (int i = start; i < cards.Count; i++)
        {
            current.Add(cards[i]);
            GetCombinationsHelper(cards, size, i + 1, current, result);
            current.RemoveAt(current.Count - 1);
        }
    }

    /// <summary>
    /// Determines the winner(s) from a list of players with their evaluated hands.
    /// </summary>
    public static List<(GamePlayer Player, HandEvaluation Hand)> DetermineWinners(
        List<(GamePlayer Player, HandEvaluation Hand)> playerHands)
    {
        if (playerHands.Count == 0) return [];

        var sorted = playerHands.OrderByDescending(ph => ph.Hand).ToList();
        var bestHand = sorted[0].Hand;

        return sorted.Where(ph => ph.Hand.CompareTo(bestHand) == 0).ToList();
    }
}

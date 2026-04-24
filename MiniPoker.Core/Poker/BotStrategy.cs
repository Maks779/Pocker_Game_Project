using MiniPoker.Core.Models;

namespace MiniPoker.Core.Poker;

/// <summary>
/// Implements bot decision-making logic for poker.
/// Bots evaluate their hand strength and make decisions accordingly.
/// </summary>
public class BotStrategy
{
    private readonly Random _random;

    public BotStrategy(Random? random = null)
    {
        _random = random ?? new Random();
    }

    /// <summary>
    /// Decides what action a bot should take given the current game state.
    /// </summary>
    public (PlayerAction Action, int RaiseAmount) Decide(
        GamePlayer bot, List<Card> communityCards, int currentBet, int pot)
    {
        int callAmount = currentBet - bot.CurrentBet;
        double handStrength = EvaluateHandStrength(bot.HoleCards, communityCards);

        // Add some randomness to make bots less predictable
        double noise = (_random.NextDouble() - 0.5) * 0.2;
        double adjustedStrength = Math.Clamp(handStrength + noise, 0, 1);

        const double foldThreshold = 0.25;
        const double raiseThreshold = 0.6;

        // No bet to call — check or raise
        if (callAmount <= 0)
        {
            if (adjustedStrength > raiseThreshold)
                return (PlayerAction.Raise, CalculateRaiseAmount(bot, pot, adjustedStrength));
            return (PlayerAction.Check, 0);
        }

        // Need to call a bet
        if (adjustedStrength < foldThreshold)
            return (PlayerAction.Fold, 0);

        if (adjustedStrength > raiseThreshold && bot.Chips > callAmount * 2)
            return (PlayerAction.Raise, CalculateRaiseAmount(bot, pot, adjustedStrength));

        return (PlayerAction.Call, 0);
    }

    private double EvaluateHandStrength(List<Card> holeCards, List<Card> communityCards)
    {
        if (communityCards.Count == 0)
            return EvaluateHoleCards(holeCards);

        var allCards = new List<Card>(holeCards);
        allCards.AddRange(communityCards);

        if (allCards.Count < 5) return EvaluateHoleCards(holeCards);

        var evaluation = HandEvaluator.Evaluate(allCards);
        return evaluation.Rank switch
        {
            HandRank.RoyalFlush => 1.0,
            HandRank.StraightFlush => 0.95,
            HandRank.FourOfAKind => 0.90,
            HandRank.FullHouse => 0.82,
            HandRank.Flush => 0.75,
            HandRank.Straight => 0.68,
            HandRank.ThreeOfAKind => 0.55,
            HandRank.TwoPair => 0.45,
            HandRank.OnePair => 0.32,
            _ => 0.15
        };
    }

    private double EvaluateHoleCards(List<Card> holeCards)
    {
        if (holeCards.Count < 2) return 0.2;

        var card1 = holeCards[0];
        var card2 = holeCards[1];

        // Pocket pair
        if (card1.Rank == card2.Rank)
            return 0.5 + ((int)card1.Rank - 2) / 24.0;

        int highRank = Math.Max((int)card1.Rank, (int)card2.Rank);
        int lowRank = Math.Min((int)card1.Rank, (int)card2.Rank);
        double strength = (highRank + lowRank - 4) / 24.0;

        if (card1.Suit == card2.Suit) strength += 0.05; // Suited bonus
        if (Math.Abs((int)card1.Rank - (int)card2.Rank) == 1) strength += 0.04; // Connected bonus

        return Math.Clamp(strength, 0, 1);
    }

    private int CalculateRaiseAmount(GamePlayer bot, int pot, double strength)
    {
        int raiseAmount = (int)(pot * (0.5 + (strength - 0.5)));
        return Math.Clamp(raiseAmount, 10, bot.Chips);
    }
}

using MiniPoker.Core.Models;

namespace MiniPoker.Core.Poker;

/// <summary>
/// Bot difficulty levels affecting decision quality.
/// </summary>
public enum BotDifficulty
{
    Easy,
    Medium,
    Hard
}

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
        GamePlayer bot,
        List<Card> communityCards,
        int currentBet,
        int pot,
        BotDifficulty difficulty)
    {
        int callAmount = currentBet - bot.CurrentBet;

        // If we have community cards, evaluate hand strength
        double handStrength = EvaluateHandStrength(bot.HoleCards, communityCards);

        // Add randomness based on difficulty
        double noise = difficulty switch
        {
            BotDifficulty.Easy => (_random.NextDouble() - 0.5) * 0.4,
            BotDifficulty.Medium => (_random.NextDouble() - 0.5) * 0.2,
            BotDifficulty.Hard => (_random.NextDouble() - 0.5) * 0.1,
            _ => 0
        };

        double adjustedStrength = Math.Clamp(handStrength + noise, 0, 1);

        // Decision thresholds
        double foldThreshold = difficulty switch
        {
            BotDifficulty.Easy => 0.15,
            BotDifficulty.Medium => 0.25,
            BotDifficulty.Hard => 0.30,
            _ => 0.2
        };

        double raiseThreshold = difficulty switch
        {
            BotDifficulty.Easy => 0.7,
            BotDifficulty.Medium => 0.6,
            BotDifficulty.Hard => 0.55,
            _ => 0.6
        };

        // No bet to call
        if (callAmount <= 0)
        {
            if (adjustedStrength > raiseThreshold)
            {
                int raiseAmount = CalculateRaiseAmount(bot, pot, adjustedStrength);
                return (PlayerAction.Raise, raiseAmount);
            }
            return (PlayerAction.Check, 0);
        }

        // Need to call a bet
        double potOdds = callAmount > 0 ? (double)callAmount / (pot + callAmount) : 0;

        if (adjustedStrength < foldThreshold || (adjustedStrength < potOdds && _random.NextDouble() > 0.3))
        {
            return (PlayerAction.Fold, 0);
        }

        if (adjustedStrength > raiseThreshold && bot.Chips > callAmount * 2)
        {
            int raiseAmount = CalculateRaiseAmount(bot, pot, adjustedStrength);
            return (PlayerAction.Raise, raiseAmount);
        }

        // All-in with very strong hand and low chips
        if (adjustedStrength > 0.8 && bot.Chips <= callAmount * 3)
        {
            return (PlayerAction.AllIn, bot.Chips);
        }

        return (PlayerAction.Call, 0);
    }

    private double EvaluateHandStrength(List<Card> holeCards, List<Card> communityCards)
    {
        if (communityCards.Count == 0)
        {
            // Pre-flop: evaluate hole cards only
            return EvaluateHoleCards(holeCards);
        }

        // Post-flop: evaluate full hand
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
            HandRank.HighCard => 0.15,
            _ => 0.1
        };
    }

    private double EvaluateHoleCards(List<Card> holeCards)
    {
        if (holeCards.Count < 2) return 0.2;

        var card1 = holeCards[0];
        var card2 = holeCards[1];

        double strength = 0.2;

        // Pocket pair
        if (card1.Rank == card2.Rank)
        {
            strength = 0.5 + ((int)card1.Rank - 2) / 24.0;
        }
        else
        {
            // High cards
            int highRank = Math.Max((int)card1.Rank, (int)card2.Rank);
            int lowRank = Math.Min((int)card1.Rank, (int)card2.Rank);

            strength = (highRank + lowRank - 4) / 24.0;

            // Suited bonus
            if (card1.Suit == card2.Suit) strength += 0.05;

            // Connected bonus
            if (Math.Abs((int)card1.Rank - (int)card2.Rank) == 1) strength += 0.04;
        }

        return Math.Clamp(strength, 0, 1);
    }

    private int CalculateRaiseAmount(GamePlayer bot, int pot, double strength)
    {
        // Raise between 50% and 100% of the pot based on hand strength
        double raiseRatio = 0.5 + (strength - 0.5);
        int raiseAmount = (int)(pot * raiseRatio);
        raiseAmount = Math.Max(raiseAmount, 10); // Minimum raise
        raiseAmount = Math.Min(raiseAmount, bot.Chips); // Can't bet more than we have
        return raiseAmount;
    }
}

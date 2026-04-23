using MiniPoker.Core.Models;
using MiniPoker.Core.Poker;

namespace MiniPoker.Tests;

/// <summary>
/// Tests for the HandEvaluator class - verifies correct recognition of all poker hands.
/// </summary>
public class HandEvaluatorTests
{
    [Fact]
    public void Evaluate_RoyalFlush_ReturnsRoyalFlush()
    {
        var cards = new List<Card>
        {
            new(Rank.Ten, Suit.Spades),
            new(Rank.Jack, Suit.Spades),
            new(Rank.Queen, Suit.Spades),
            new(Rank.King, Suit.Spades),
            new(Rank.Ace, Suit.Spades)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.RoyalFlush, result.Rank);
    }

    [Fact]
    public void Evaluate_StraightFlush_ReturnsStraightFlush()
    {
        var cards = new List<Card>
        {
            new(Rank.Five, Suit.Hearts),
            new(Rank.Six, Suit.Hearts),
            new(Rank.Seven, Suit.Hearts),
            new(Rank.Eight, Suit.Hearts),
            new(Rank.Nine, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.StraightFlush, result.Rank);
    }

    [Fact]
    public void Evaluate_FourOfAKind_ReturnsFourOfAKind()
    {
        var cards = new List<Card>
        {
            new(Rank.Ace, Suit.Hearts),
            new(Rank.Ace, Suit.Diamonds),
            new(Rank.Ace, Suit.Clubs),
            new(Rank.Ace, Suit.Spades),
            new(Rank.King, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.FourOfAKind, result.Rank);
    }

    [Fact]
    public void Evaluate_FullHouse_ReturnsFullHouse()
    {
        var cards = new List<Card>
        {
            new(Rank.King, Suit.Hearts),
            new(Rank.King, Suit.Diamonds),
            new(Rank.King, Suit.Clubs),
            new(Rank.Queen, Suit.Hearts),
            new(Rank.Queen, Suit.Spades)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.FullHouse, result.Rank);
    }

    [Fact]
    public void Evaluate_Flush_ReturnsFlush()
    {
        var cards = new List<Card>
        {
            new(Rank.Two, Suit.Diamonds),
            new(Rank.Five, Suit.Diamonds),
            new(Rank.Eight, Suit.Diamonds),
            new(Rank.Jack, Suit.Diamonds),
            new(Rank.Ace, Suit.Diamonds)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.Flush, result.Rank);
    }

    [Fact]
    public void Evaluate_Straight_ReturnsStraight()
    {
        var cards = new List<Card>
        {
            new(Rank.Three, Suit.Hearts),
            new(Rank.Four, Suit.Diamonds),
            new(Rank.Five, Suit.Clubs),
            new(Rank.Six, Suit.Spades),
            new(Rank.Seven, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.Straight, result.Rank);
    }

    [Fact]
    public void Evaluate_AceLowStraight_ReturnsStraight()
    {
        var cards = new List<Card>
        {
            new(Rank.Ace, Suit.Hearts),
            new(Rank.Two, Suit.Diamonds),
            new(Rank.Three, Suit.Clubs),
            new(Rank.Four, Suit.Spades),
            new(Rank.Five, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.Straight, result.Rank);
        Assert.Equal(5, result.Kickers[0]); // 5-high straight
    }

    [Fact]
    public void Evaluate_ThreeOfAKind_ReturnsThreeOfAKind()
    {
        var cards = new List<Card>
        {
            new(Rank.Seven, Suit.Hearts),
            new(Rank.Seven, Suit.Diamonds),
            new(Rank.Seven, Suit.Clubs),
            new(Rank.King, Suit.Spades),
            new(Rank.Two, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.ThreeOfAKind, result.Rank);
    }

    [Fact]
    public void Evaluate_TwoPair_ReturnsTwoPair()
    {
        var cards = new List<Card>
        {
            new(Rank.Ten, Suit.Hearts),
            new(Rank.Ten, Suit.Diamonds),
            new(Rank.Five, Suit.Clubs),
            new(Rank.Five, Suit.Spades),
            new(Rank.Ace, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.TwoPair, result.Rank);
    }

    [Fact]
    public void Evaluate_OnePair_ReturnsOnePair()
    {
        var cards = new List<Card>
        {
            new(Rank.Jack, Suit.Hearts),
            new(Rank.Jack, Suit.Diamonds),
            new(Rank.Three, Suit.Clubs),
            new(Rank.Seven, Suit.Spades),
            new(Rank.King, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.OnePair, result.Rank);
    }

    [Fact]
    public void Evaluate_HighCard_ReturnsHighCard()
    {
        var cards = new List<Card>
        {
            new(Rank.Two, Suit.Hearts),
            new(Rank.Five, Suit.Diamonds),
            new(Rank.Eight, Suit.Clubs),
            new(Rank.Jack, Suit.Spades),
            new(Rank.Ace, Suit.Hearts)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.HighCard, result.Rank);
    }

    [Fact]
    public void Evaluate_SevenCards_FindsBestHand()
    {
        // 7 cards including a flush in hearts
        var cards = new List<Card>
        {
            new(Rank.Two, Suit.Hearts),
            new(Rank.Five, Suit.Hearts),
            new(Rank.Eight, Suit.Hearts),
            new(Rank.Jack, Suit.Hearts),
            new(Rank.Ace, Suit.Hearts),
            new(Rank.Three, Suit.Clubs),
            new(Rank.King, Suit.Spades)
        };

        var result = HandEvaluator.Evaluate(cards);

        Assert.Equal(HandRank.Flush, result.Rank);
    }

    [Fact]
    public void Evaluate_ThrowsOnLessThanFiveCards()
    {
        var cards = new List<Card>
        {
            new(Rank.Ace, Suit.Hearts),
            new(Rank.King, Suit.Spades)
        };

        Assert.Throws<ArgumentException>(() => HandEvaluator.Evaluate(cards));
    }

    [Fact]
    public void DetermineWinners_SingleWinner_ReturnsCorrectly()
    {
        var player1 = new GamePlayer("Player1", 1000, false);
        var player2 = new GamePlayer("Player2", 1000, true);

        var hand1 = new HandEvaluation(HandRank.OnePair, [10, 8, 5, 3], "Pair of Tens");
        var hand2 = new HandEvaluation(HandRank.HighCard, [14, 10, 8, 5, 3], "High Card Ace");

        var playerHands = new List<(GamePlayer, HandEvaluation)>
        {
            (player1, hand1),
            (player2, hand2)
        };

        var winners = HandEvaluator.DetermineWinners(playerHands);

        Assert.Single(winners);
        Assert.Equal("Player1", winners[0].Player.Name);
    }

    [Fact]
    public void DetermineWinners_Tie_ReturnsBothPlayers()
    {
        var player1 = new GamePlayer("Player1", 1000, false);
        var player2 = new GamePlayer("Player2", 1000, true);

        var hand1 = new HandEvaluation(HandRank.OnePair, [10, 8, 5, 3], "Pair of Tens");
        var hand2 = new HandEvaluation(HandRank.OnePair, [10, 8, 5, 3], "Pair of Tens");

        var playerHands = new List<(GamePlayer, HandEvaluation)>
        {
            (player1, hand1),
            (player2, hand2)
        };

        var winners = HandEvaluator.DetermineWinners(playerHands);

        Assert.Equal(2, winners.Count);
    }

    [Fact]
    public void HandEvaluation_CompareTo_HigherRankWins()
    {
        var flush = new HandEvaluation(HandRank.Flush, [14, 10, 8, 5, 3], "Flush");
        var pair = new HandEvaluation(HandRank.OnePair, [14, 10, 8, 5], "Pair");

        Assert.True(flush > pair);
        Assert.True(pair < flush);
    }

    [Fact]
    public void HandEvaluation_CompareTo_SameRank_KickersDecide()
    {
        var highPair = new HandEvaluation(HandRank.OnePair, [14, 10, 8, 5], "Pair of Aces");
        var lowPair = new HandEvaluation(HandRank.OnePair, [10, 8, 5, 3], "Pair of Tens");

        Assert.True(highPair > lowPair);
    }
}

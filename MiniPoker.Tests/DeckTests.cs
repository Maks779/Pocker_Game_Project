using MiniPoker.Core.Models;

namespace MiniPoker.Tests;

/// <summary>
/// Tests for the Deck class.
/// </summary>
public class DeckTests
{
    [Fact]
    public void NewDeck_Has52Cards()
    {
        var deck = new Deck();
        Assert.Equal(52, deck.CardsRemaining);
    }

    [Fact]
    public void Deal_ReducesCardCount()
    {
        var deck = new Deck();
        deck.Deal();
        Assert.Equal(51, deck.CardsRemaining);
    }

    [Fact]
    public void Deal_MultipleCards_ReturnsCorrectCount()
    {
        var deck = new Deck();
        var cards = deck.Deal(5);
        Assert.Equal(5, cards.Count);
        Assert.Equal(47, deck.CardsRemaining);
    }

    [Fact]
    public void Deal_AllCards_NoCardsRemaining()
    {
        var deck = new Deck();
        deck.Deal(52);
        Assert.Equal(0, deck.CardsRemaining);
    }

    [Fact]
    public void Deal_EmptyDeck_ThrowsException()
    {
        var deck = new Deck();
        deck.Deal(52);
        Assert.Throws<InvalidOperationException>(() => deck.Deal());
    }

    [Fact]
    public void Reset_RestoresFullDeck()
    {
        var deck = new Deck();
        deck.Deal(30);
        deck.Reset();
        Assert.Equal(52, deck.CardsRemaining);
    }

    [Fact]
    public void Shuffle_ChangesCardOrder()
    {
        // Use a fixed seed for reproducibility
        var deck1 = new Deck(new Random(42));
        var firstCard1 = deck1.Deal();

        var deck2 = new Deck(new Random(99));
        var firstCard2 = deck2.Deal();

        // Different seeds should (very likely) produce different first cards
        // Note: This is probabilistic but extremely unlikely to fail
        Assert.NotEqual(firstCard1, firstCard2);
    }

    [Fact]
    public void Deal_AllCardsUnique()
    {
        var deck = new Deck();
        var allCards = deck.Deal(52);
        var uniqueCards = allCards.Distinct().ToList();
        Assert.Equal(52, uniqueCards.Count);
    }

    [Fact]
    public void Deal_ContainsAllSuitsAndRanks()
    {
        var deck = new Deck();
        var allCards = deck.Deal(52);

        var suits = allCards.Select(c => c.Suit).Distinct().ToList();
        var ranks = allCards.Select(c => c.Rank).Distinct().ToList();

        Assert.Equal(4, suits.Count);
        Assert.Equal(13, ranks.Count);
    }
}

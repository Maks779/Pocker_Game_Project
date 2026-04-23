namespace MiniPoker.Core.Models;

/// <summary>
/// Represents a standard 52-card deck with shuffle and deal capabilities.
/// </summary>
public class Deck
{
    private readonly List<Card> _cards;
    private readonly Random _random;
    private int _currentIndex;

    public int CardsRemaining => _cards.Count - _currentIndex;

    public Deck(Random? random = null)
    {
        _random = random ?? new Random();
        _cards = [];
        _currentIndex = 0;
        InitializeDeck();
        Shuffle();
    }

    private void InitializeDeck()
    {
        _cards.Clear();
        _currentIndex = 0;

        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                _cards.Add(new Card(rank, suit));
            }
        }
    }

    /// <summary>
    /// Shuffles the deck using Fisher-Yates algorithm.
    /// </summary>
    public void Shuffle()
    {
        _currentIndex = 0;
        for (int i = _cards.Count - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    /// <summary>
    /// Deals a single card from the top of the deck.
    /// </summary>
    public Card Deal()
    {
        if (_currentIndex >= _cards.Count)
            throw new InvalidOperationException("No more cards in the deck.");

        return _cards[_currentIndex++];
    }

    /// <summary>
    /// Deals multiple cards from the deck.
    /// </summary>
    public List<Card> Deal(int count)
    {
        var hand = new List<Card>(count);
        for (int i = 0; i < count; i++)
        {
            hand.Add(Deal());
        }
        return hand;
    }

    /// <summary>
    /// Resets and reshuffles the deck.
    /// </summary>
    public void Reset()
    {
        InitializeDeck();
        Shuffle();
    }
}

namespace MiniPoker.Core.Models;

/// <summary>
/// Represents a player within an active poker game.
/// </summary>
public class GamePlayer
{
    public string Name { get; set; }
    public int Chips { get; set; }
    public List<Card> HoleCards { get; set; } = [];
    public bool IsBot { get; set; }
    public bool HasFolded { get; set; }
    public bool IsAllIn { get; set; }
    public int CurrentBet { get; set; }
    public int? DatabaseId { get; set; }

    public GamePlayer(string name, int chips, bool isBot, int? databaseId = null)
    {
        Name = name;
        Chips = chips;
        IsBot = isBot;
        DatabaseId = databaseId;
    }

    public bool IsActive => !HasFolded && Chips > 0;

    public void ResetForNewRound()
    {
        HoleCards.Clear();
        HasFolded = false;
        IsAllIn = false;
        CurrentBet = 0;
    }

    public int PlaceBet(int amount)
    {
        int actualBet = Math.Min(amount, Chips);
        Chips -= actualBet;
        CurrentBet += actualBet;
        if (Chips == 0) IsAllIn = true;
        return actualBet;
    }
}

/// <summary>
/// Possible player actions during a betting round.
/// </summary>
public enum PlayerAction
{
    Fold,
    Check,
    Call,
    Raise,
    AllIn
}

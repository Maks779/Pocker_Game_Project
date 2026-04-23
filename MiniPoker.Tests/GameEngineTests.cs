using MiniPoker.Core.Models;
using MiniPoker.Core.Poker;

namespace MiniPoker.Tests;

/// <summary>
/// Tests for the GameEngine class.
/// </summary>
public class GameEngineTests
{
    [Fact]
    public void SetupGame_WithTwoPlayers_Succeeds()
    {
        var engine = new GameEngine();
        var players = new List<GamePlayer>
        {
            new("Human", 1000, false),
            new("Bot", 1000, true)
        };

        engine.SetupGame(players);

        Assert.Equal(2, engine.Players.Count);
    }

    [Fact]
    public void SetupGame_WithOnePlayer_ThrowsException()
    {
        var engine = new GameEngine();
        var players = new List<GamePlayer>
        {
            new("Human", 1000, false)
        };

        Assert.Throws<ArgumentException>(() => engine.SetupGame(players));
    }

    [Fact]
    public void PlayRound_AllBots_CompletesSuccessfully()
    {
        var engine = new GameEngine(new Random(42));
        var players = new List<GamePlayer>
        {
            new("Bot1", 1000, true),
            new("Bot2", 1000, true),
            new("Bot3", 1000, true)
        };

        engine.SetupGame(players);
        var result = engine.PlayRound();

        Assert.NotNull(result);
        Assert.True(result.Winners.Count > 0);
        Assert.True(result.PotSize > 0);
    }

    [Fact]
    public void PlayRound_WithHumanAction_CompletesSuccessfully()
    {
        var engine = new GameEngine(new Random(42));
        var players = new List<GamePlayer>
        {
            new("Human", 1000, false),
            new("Bot1", 1000, true)
        };

        engine.SetupGame(players);

        // Always call or check
        engine.GetHumanAction = (player, currentBet, pot) =>
        {
            int callAmount = currentBet - player.CurrentBet;
            if (callAmount > 0)
                return (PlayerAction.Call, 0);
            return (PlayerAction.Check, 0);
        };

        var result = engine.PlayRound();

        Assert.NotNull(result);
        Assert.True(result.Winners.Count > 0);
    }

    [Fact]
    public void PlayRound_HumanAlwaysFolds_CompletesWithWinner()
    {
        var engine = new GameEngine(new Random(42));
        var players = new List<GamePlayer>
        {
            new("Human", 1000, false),
            new("Bot1", 1000, true)
        };

        engine.SetupGame(players);

        // Always fold unconditionally
        engine.GetHumanAction = (player, currentBet, pot) =>
        {
            return (PlayerAction.Fold, 0);
        };

        var result = engine.PlayRound();

        Assert.NotNull(result);
        Assert.True(result.Winners.Count >= 1);
        Assert.True(result.PotSize > 0);
    }

    [Fact]
    public void PlayRound_PreservesChipTotal()
    {
        var engine = new GameEngine(new Random(42));
        var players = new List<GamePlayer>
        {
            new("Bot1", 1000, true),
            new("Bot2", 1000, true)
        };

        int totalBefore = players.Sum(p => p.Chips);
        engine.SetupGame(players);
        engine.PlayRound();
        int totalAfter = players.Sum(p => p.Chips);

        // Total chips should remain the same (zero-sum game)
        Assert.Equal(totalBefore, totalAfter);
    }

    [Fact]
    public void PlayRound_MultipleBots_ProducesResult()
    {
        var engine = new GameEngine(new Random(123));
        var players = new List<GamePlayer>
        {
            new("Bot1", 500, true),
            new("Bot2", 500, true),
            new("Bot3", 500, true),
            new("Bot4", 500, true)
        };

        engine.SetupGame(players);
        var result = engine.PlayRound();

        Assert.NotNull(result);
        Assert.True(result.Winners.Count >= 1);
    }

    [Fact]
    public void GamePlayer_PlaceBet_DeductsChips()
    {
        var player = new GamePlayer("Test", 1000, false);
        int bet = player.PlaceBet(200);

        Assert.Equal(200, bet);
        Assert.Equal(800, player.Chips);
        Assert.Equal(200, player.CurrentBet);
    }

    [Fact]
    public void GamePlayer_PlaceBet_CantExceedChips()
    {
        var player = new GamePlayer("Test", 100, false);
        int bet = player.PlaceBet(200);

        Assert.Equal(100, bet);
        Assert.Equal(0, player.Chips);
        Assert.True(player.IsAllIn);
    }

    [Fact]
    public void GamePlayer_ResetForNewRound_ClearsState()
    {
        var player = new GamePlayer("Test", 1000, false);
        player.HoleCards.Add(new Card(Rank.Ace, Suit.Spades));
        player.HasFolded = true;
        player.CurrentBet = 100;

        player.ResetForNewRound();

        Assert.Empty(player.HoleCards);
        Assert.False(player.HasFolded);
        Assert.Equal(0, player.CurrentBet);
    }

    [Fact]
    public void GameEngine_Events_AreRaised()
    {
        var engine = new GameEngine(new Random(42));
        var players = new List<GamePlayer>
        {
            new("Bot1", 1000, true),
            new("Bot2", 1000, true)
        };

        var messages = new List<string>();
        engine.OnGameEvent += (_, e) => messages.Add(e.Message);

        engine.SetupGame(players);
        engine.PlayRound();

        Assert.True(messages.Count > 0);
        Assert.Contains(messages, m => m.Contains("New Round"));
    }

    [Fact]
    public void Card_ToString_FormatsCorrectly()
    {
        var aceOfSpades = new Card(Rank.Ace, Suit.Spades);
        Assert.Equal("A♠", aceOfSpades.ToString());

        var tenOfHearts = new Card(Rank.Ten, Suit.Hearts);
        Assert.Equal("10♥", tenOfHearts.ToString());

        var twoOfClubs = new Card(Rank.Two, Suit.Clubs);
        Assert.Equal("2♣", twoOfClubs.ToString());
    }

    [Fact]
    public void PlayerEntity_WinRate_CalculatesCorrectly()
    {
        var player = new PlayerEntity
        {
            GamesPlayed = 10,
            GamesWon = 3
        };

        Assert.Equal(30.0, player.WinRate);
    }

    [Fact]
    public void PlayerEntity_WinRate_ZeroGames_ReturnsZero()
    {
        var player = new PlayerEntity();
        Assert.Equal(0, player.WinRate);
    }

    [Fact]
    public void PlayerEntity_NetProfit_CalculatesCorrectly()
    {
        var player = new PlayerEntity
        {
            TotalChipsWon = 5000,
            TotalChipsLost = 3000
        };

        Assert.Equal(2000, player.NetProfit);
    }
}

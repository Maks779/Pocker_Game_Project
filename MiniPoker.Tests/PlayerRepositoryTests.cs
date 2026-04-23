using Microsoft.EntityFrameworkCore;
using MiniPoker.Core.Data;
using MiniPoker.Core.Models;

namespace MiniPoker.Tests;

/// <summary>
/// Tests for PlayerRepository using InMemory database.
/// </summary>
public class PlayerRepositoryTests : IDisposable
{
    private readonly PokerDbContext _context;
    private readonly PlayerRepository _repository;

    public PlayerRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<PokerDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PokerDbContext(options);
        _repository = new PlayerRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetOrCreatePlayer_CreatesNewPlayer()
    {
        var player = await _repository.GetOrCreatePlayerAsync("TestPlayer");

        Assert.NotNull(player);
        Assert.Equal("TestPlayer", player.Name);
        Assert.Equal(1000, player.Chips);
    }

    [Fact]
    public async Task GetOrCreatePlayer_ReturnsExistingPlayer()
    {
        await _repository.GetOrCreatePlayerAsync("TestPlayer");
        var player = await _repository.GetOrCreatePlayerAsync("TestPlayer");

        Assert.Equal("TestPlayer", player.Name);
        Assert.Equal(1, await _context.Players.CountAsync());
    }

    [Fact]
    public async Task UpdatePlayerAfterGame_Win_UpdatesCorrectly()
    {
        var player = await _repository.GetOrCreatePlayerAsync("Winner");
        await _repository.UpdatePlayerAfterGameAsync(player.Id, true, 500, 5);

        var updated = await _repository.GetPlayerByIdAsync(player.Id);

        Assert.NotNull(updated);
        Assert.Equal(1, updated.GamesPlayed);
        Assert.Equal(1, updated.GamesWon);
        Assert.Equal(500, updated.TotalChipsWon);
        Assert.Equal(1500, updated.Chips);
    }

    [Fact]
    public async Task UpdatePlayerAfterGame_Loss_UpdatesCorrectly()
    {
        var player = await _repository.GetOrCreatePlayerAsync("Loser");
        await _repository.UpdatePlayerAfterGameAsync(player.Id, false, -200, 1);

        var updated = await _repository.GetPlayerByIdAsync(player.Id);

        Assert.NotNull(updated);
        Assert.Equal(1, updated.GamesPlayed);
        Assert.Equal(0, updated.GamesWon);
        Assert.Equal(200, updated.TotalChipsLost);
        Assert.Equal(800, updated.Chips);
    }

    [Fact]
    public async Task ClaimDailyBonus_LowChips_GivesBonus()
    {
        var player = await _repository.GetOrCreatePlayerAsync("BrokePlayer");
        await _repository.UpdateChipsAsync(player.Id, 50);

        int bonus = await _repository.ClaimDailyBonusAsync(player.Id);

        Assert.Equal(500, bonus);
        var updated = await _repository.GetPlayerByIdAsync(player.Id);
        Assert.Equal(550, updated!.Chips);
    }

    [Fact]
    public async Task ClaimDailyBonus_EnoughChips_ReturnsZero()
    {
        var player = await _repository.GetOrCreatePlayerAsync("RichPlayer");

        int bonus = await _repository.ClaimDailyBonusAsync(player.Id);

        Assert.Equal(0, bonus);
    }

    [Fact]
    public async Task GetLeaderboard_ReturnsOrderedByChips()
    {
        var player1 = await _repository.GetOrCreatePlayerAsync("Player1");
        var player2 = await _repository.GetOrCreatePlayerAsync("Player2");

        await _repository.UpdatePlayerAfterGameAsync(player1.Id, true, 500, 1);
        await _repository.UpdatePlayerAfterGameAsync(player2.Id, true, 1000, 1);

        var leaderboard = await _repository.GetLeaderboardAsync();

        Assert.Equal(2, leaderboard.Count);
        Assert.Equal("Player2", leaderboard[0].Name);
    }

    [Fact]
    public async Task GetAllPlayers_ReturnsAll()
    {
        await _repository.GetOrCreatePlayerAsync("Player1");
        await _repository.GetOrCreatePlayerAsync("Player2");
        await _repository.GetOrCreatePlayerAsync("Player3");

        var all = await _repository.GetAllPlayersAsync();

        Assert.Equal(3, all.Count);
    }

    [Fact]
    public async Task UpdateChips_SetsCorrectAmount()
    {
        var player = await _repository.GetOrCreatePlayerAsync("ChipTest");
        await _repository.UpdateChipsAsync(player.Id, 5000);

        var updated = await _repository.GetPlayerByIdAsync(player.Id);
        Assert.Equal(5000, updated!.Chips);
    }
}

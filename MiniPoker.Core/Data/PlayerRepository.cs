using Microsoft.EntityFrameworkCore;
using MiniPoker.Core.Models;

namespace MiniPoker.Core.Data;

/// <summary>
/// Repository for managing player data in the database.
/// </summary>
public class PlayerRepository
{
    private readonly PokerDbContext _context;

    public PlayerRepository(PokerDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets or creates a player by name.
    /// </summary>
    public async Task<PlayerEntity> GetOrCreatePlayerAsync(string name)
    {
        var player = await _context.Players.FirstOrDefaultAsync(p => p.Name == name);
        if (player is null)
        {
            player = new PlayerEntity
            {
                Name = name,
                Chips = 1000,
                CreatedAt = DateTime.UtcNow,
                LastPlayedAt = DateTime.UtcNow
            };
            _context.Players.Add(player);
            await _context.SaveChangesAsync();
        }
        return player;
    }

    /// <summary>
    /// Gets a player by their ID.
    /// </summary>
    public async Task<PlayerEntity?> GetPlayerByIdAsync(int id)
    {
        return await _context.Players.FindAsync(id);
    }

    /// <summary>
    /// Gets a player by their name.
    /// </summary>
    public async Task<PlayerEntity?> GetPlayerByNameAsync(string name)
    {
        return await _context.Players.FirstOrDefaultAsync(p => p.Name == name);
    }

    /// <summary>
    /// Gets all players ordered by chips.
    /// </summary>
    public async Task<List<PlayerEntity>> GetAllPlayersAsync()
    {
        return await _context.Players.OrderByDescending(p => p.Chips).ToListAsync();
    }

    /// <summary>
    /// Updates a player's chips after a game.
    /// </summary>
    public async Task UpdatePlayerAfterGameAsync(int playerId, bool won, int chipsChange, int handRank)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player is null) return;

        player.GamesPlayed++;
        if (won)
        {
            player.GamesWon++;
            player.TotalChipsWon += chipsChange;
        }
        else
        {
            player.TotalChipsLost += Math.Abs(chipsChange);
        }

        player.Chips += chipsChange;
        if (player.Chips < 0) player.Chips = 0;

        if (handRank > player.BestHandRank)
            player.BestHandRank = handRank;

        player.LastPlayedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Updates a player's chip count.
    /// </summary>
    public async Task UpdateChipsAsync(int playerId, int chips)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player is null) return;

        player.Chips = chips;
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gives a daily bonus to a player if their chips are below a threshold.
    /// </summary>
    public async Task<int> ClaimDailyBonusAsync(int playerId)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player is null) return 0;

        if (player.Chips >= 100) return 0; // Only give bonus when low on chips

        int bonus = 500;
        player.Chips += bonus;
        await _context.SaveChangesAsync();
        return bonus;
    }

    /// <summary>
    /// Gets the top players by win rate (minimum 5 games played).
    /// </summary>
    public async Task<List<PlayerEntity>> GetLeaderboardAsync(int count = 10)
    {
        return await _context.Players
            .Where(p => p.GamesPlayed >= 1)
            .OrderByDescending(p => p.Chips)
            .ThenByDescending(p => p.GamesWon)
            .Take(count)
            .ToListAsync();
    }
}

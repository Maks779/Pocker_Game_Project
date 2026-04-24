using Microsoft.EntityFrameworkCore;
using MiniPoker.Core.Models;

namespace MiniPoker.Core.Data;

/// <summary>
/// Service for tracking and retrieving game statistics.
/// </summary>
public class StatisticsService
{
    private readonly PokerDbContext _context;

    public StatisticsService(PokerDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Records a completed game to the database.
    /// </summary>
    public async Task RecordGameAsync(string winnerName, string winningHand, int potSize, int playerCount, int playerId)
    {
        var record = new GameRecord
        {
            WinnerName = winnerName,
            WinningHand = winningHand,
            PotSize = potSize,
            PlayerCount = playerCount,
            PlayerId = playerId,
            PlayedAt = DateTime.UtcNow
        };

        _context.GameRecords.Add(record);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Gets the recent game history for a player.
    /// </summary>
    public async Task<List<GameRecord>> GetRecentGamesAsync(int playerId, int count = 10)
    {
        return await _context.GameRecords
            .Where(g => g.PlayerId == playerId)
            .OrderByDescending(g => g.PlayedAt)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// Gets statistics for a specific player.
    /// </summary>
    public async Task<PlayerStats> GetPlayerStatsAsync(int playerId)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player is null)
            return new PlayerStats();

        return new PlayerStats
        {
            PlayerName = player.Name,
            TotalGames = player.GamesPlayed,
            GamesWon = player.GamesWon,
            CurrentChips = player.Chips,
            WinRate = player.WinRate,
            BestHandRank = (HandRank)player.BestHandRank,
            MemberSince = player.CreatedAt
        };
    }
}

/// <summary>
/// Statistics summary for a single player.
/// </summary>
public record PlayerStats
{
    public string PlayerName { get; init; } = "";
    public int TotalGames { get; init; }
    public int GamesWon { get; init; }
    public int CurrentChips { get; init; }
    public double WinRate { get; init; }
    public HandRank BestHandRank { get; init; }
    public DateTime MemberSince { get; init; }
}

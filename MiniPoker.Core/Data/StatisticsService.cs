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
    /// Gets overall statistics for a specific player.
    /// </summary>
    public async Task<PlayerStats> GetPlayerStatsAsync(int playerId)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player is null)
            return new PlayerStats();

        var games = await _context.GameRecords
            .Where(g => g.PlayerId == playerId)
            .ToListAsync();

        var gamesWon = games.Count(g => g.WinnerName == player.Name);

        // Most common winning hand
        var bestHand = games
            .Where(g => g.WinnerName == player.Name)
            .GroupBy(g => g.WinningHand)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key ?? "N/A";

        var biggestWin = games
            .Where(g => g.WinnerName == player.Name)
            .Select(g => g.PotSize)
            .DefaultIfEmpty(0)
            .Max();

        return new PlayerStats
        {
            PlayerName = player.Name,
            TotalGames = player.GamesPlayed,
            GamesWon = player.GamesWon,
            CurrentChips = player.Chips,
            TotalChipsWon = player.TotalChipsWon,
            TotalChipsLost = player.TotalChipsLost,
            NetProfit = player.NetProfit,
            WinRate = player.WinRate,
            BestHandRank = (HandRank)player.BestHandRank,
            MostCommonWinningHand = bestHand,
            BiggestPotWon = biggestWin,
            MemberSince = player.CreatedAt
        };
    }

    /// <summary>
    /// Gets global statistics across all games.
    /// </summary>
    public async Task<GlobalStats> GetGlobalStatsAsync()
    {
        var totalGames = await _context.GameRecords.CountAsync();
        var totalPlayers = await _context.Players.CountAsync();
        var totalChipsInPlay = await _context.Players.SumAsync(p => p.Chips);

        var biggestPot = totalGames > 0
            ? await _context.GameRecords.MaxAsync(g => g.PotSize)
            : 0;

        return new GlobalStats
        {
            TotalGamesPlayed = totalGames,
            TotalPlayers = totalPlayers,
            TotalChipsInCirculation = totalChipsInPlay,
            BiggestPotEver = biggestPot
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
    public int TotalChipsWon { get; init; }
    public int TotalChipsLost { get; init; }
    public int NetProfit { get; init; }
    public double WinRate { get; init; }
    public HandRank BestHandRank { get; init; }
    public string MostCommonWinningHand { get; init; } = "N/A";
    public int BiggestPotWon { get; init; }
    public DateTime MemberSince { get; init; }
}

/// <summary>
/// Global game statistics.
/// </summary>
public record GlobalStats
{
    public int TotalGamesPlayed { get; init; }
    public int TotalPlayers { get; init; }
    public int TotalChipsInCirculation { get; init; }
    public int BiggestPotEver { get; init; }
}

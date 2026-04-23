using System.ComponentModel.DataAnnotations;

namespace MiniPoker.Core.Models;

/// <summary>
/// Database entity representing a player profile.
/// </summary>
public class PlayerEntity
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public int Chips { get; set; } = 1000;

    public int GamesPlayed { get; set; }

    public int GamesWon { get; set; }

    public int TotalChipsWon { get; set; }

    public int TotalChipsLost { get; set; }

    public int BestHandRank { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime LastPlayedAt { get; set; } = DateTime.UtcNow;

    public double WinRate => GamesPlayed > 0 ? (double)GamesWon / GamesPlayed * 100 : 0;

    public int NetProfit => TotalChipsWon - TotalChipsLost;
}

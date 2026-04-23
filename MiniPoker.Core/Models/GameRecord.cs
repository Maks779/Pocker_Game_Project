using System.ComponentModel.DataAnnotations;

namespace MiniPoker.Core.Models;

/// <summary>
/// Database entity storing a record of each completed game.
/// </summary>
public class GameRecord
{
    [Key]
    public int Id { get; set; }

    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public int PotSize { get; set; }

    [MaxLength(50)]
    public string WinnerName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string WinningHand { get; set; } = string.Empty;

    public int PlayerCount { get; set; }

    public int PlayerId { get; set; }
}

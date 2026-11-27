using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class GameHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string GameType { get; set; } = string.Empty; // np. "Filmdle", "PixelActor", "Quotes"

    public int Score { get; set; }

    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public bool IsDaily { get; set; }

    public DateOnly? PuzzleDate { get; set; } // dzień zagadki (dzisiejsza / wczorajsza)
}
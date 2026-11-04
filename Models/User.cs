using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "User"; // "User" lub "Admin"

    public string? AvatarUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Nawigacja 1:N (User -> GameHistories)
    public ICollection<GameHistory> GameHistories { get; set; } = new List<GameHistory>();
}
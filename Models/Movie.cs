using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class Movie
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    [Required]
    [MaxLength(80)]
    public string Genre { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Studio { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Director { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LeadingActor { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Logline { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Nawigacja N:M (Movie <-> Actor przez MovieActor)
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    // Nawigacja 1:N (Movie -> Quotes)
    public ICollection<Quote> Quotes { get; set; } = new List<Quote>();
}
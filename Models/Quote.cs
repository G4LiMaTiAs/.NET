using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class Quote
{
    public int Id { get; set; }

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    [Required]
    [MaxLength(400)]
    public string QuoteText { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string CorrectCharacter { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Distractor1 { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Distractor2 { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Distractor3 { get; set; } = string.Empty;
}
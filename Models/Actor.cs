using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class Actor
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Stage1ImageHash { get; set; } = string.Empty;

    [Required]
    public string Stage2ImageHash { get; set; } = string.Empty;

    [Required]
    public string FullImageHash { get; set; } = string.Empty;

    // Nawigacja N:M (Actor <-> Movie przez MovieActor)
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
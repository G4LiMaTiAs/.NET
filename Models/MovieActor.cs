using System.ComponentModel.DataAnnotations;

namespace Filmdle.Models;

public class MovieActor
{
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    public int ActorId { get; set; }
    public Actor Actor { get; set; } = null!;

    [MaxLength(120)]
    public string? CharacterName { get; set; }
}
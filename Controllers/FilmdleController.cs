using Filmdle.Data;
using Filmdle.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Controllers;

// Osoba 2 – Filmdle (backend)
public class FilmdleController(DailyService daily, AppDbContext db) : GameController(daily)
{
    public Task<IActionResult> Index(string? day) => GamePage(GameTypes.Filmdle, "Filmdle", "🎬", day);

    // Lista filmów do podpowiedzi
    public async Task<IActionResult> Movies() =>
        Json(await db.Movies.OrderBy(m => m.Title).Select(m => new { m.Id, m.Title, m.Year }).ToListAsync());

    public record GuessRequest(string? Day, int MovieId, int Attempt);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guess([FromBody] GuessRequest r)
    {
        var guess = await db.Movies.FindAsync(r.MovieId);
        var answer = Daily.ResolveDay(r.Day) is DateOnly date ? await Daily.MovieFor(date) : null;
        if (guess == null || answer == null) return BadRequest();

        bool correct = guess.Id == answer.Id;
        bool finished = correct || r.Attempt >= GameTypes.MaxAttempts(GameTypes.Filmdle);

        return Json(new
        {
            guess.Title,
            correct,
            finished,
            answer = finished ? answer.Title : null,
            cells = new[]
            {
                Cell(guess.Year.ToString(), guess.Year == answer.Year ? "correct" : Math.Abs(guess.Year - answer.Year) <= 5 ? "partial" : "wrong",
                     guess.Year < answer.Year ? "↑" : guess.Year > answer.Year ? "↓" : ""),
                Cell(guess.Genre, Parts(guess.Genre, answer.Genre)),
                Cell(guess.Country, Parts(guess.Country, answer.Country)),
                Cell(guess.Studio, Same(guess.Studio, answer.Studio)),
                Cell(guess.Director, Same(guess.Director, answer.Director)),
                Cell(guess.LeadingActor, Same(guess.LeadingActor, answer.LeadingActor))
            }
        });
    }

    // status: correct = zielony, partial = żółty, wrong = szary; arrow: szukany film nowszy ↑ / starszy ↓
    static object Cell(string value, string status, string arrow = "") => new { value, status, arrow };

    static string Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase) ? "correct" : "wrong";

    // Pola typu "Crime / Drama": wszystkie zgodne = correct, część = partial
    static string Parts(string a, string b)
    {
        var x = a.Split('/', StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var y = b.Split('/', StringSplitOptions.TrimEntries);
        return x.SetEquals(y) ? "correct" : x.Overlaps(y) ? "partial" : "wrong";
    }
}

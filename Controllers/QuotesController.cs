using Filmdle.Services;
using Microsoft.AspNetCore.Mvc;

namespace Filmdle.Controllers;

// Osoba 4 – Kto to powiedział?
public class QuotesController(DailyService daily) : GameController(daily)
{
    public Task<IActionResult> Index(string? day) => GamePage(GameTypes.Quotes, "Kto to powiedział?", "💬", day);

    public async Task<IActionResult> Puzzle(string? day)
    {
        var q = Daily.ResolveDay(day) is DateOnly date ? await Daily.QuoteFor(date) : null;
        if (q == null) return NotFound();

        // Tasowanie z ziarnem = Id cytatu, więc po odświeżeniu kolejność się nie zmienia
        var rng = new Random(q.Id);
        var options = new[] { q.CorrectCharacter, q.Distractor1, q.Distractor2, q.Distractor3 }.OrderBy(_ => rng.Next()).ToList();

        return Json(new { text = q.QuoteText, movie = q.Movie.Title, options });
    }

    public record GuessRequest(string? Day, string Answer);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guess([FromBody] GuessRequest r)
    {
        var q = Daily.ResolveDay(r.Day) is DateOnly date ? await Daily.QuoteFor(date) : null;
        if (q == null) return NotFound();

        return Json(new { correct = r.Answer == q.CorrectCharacter, answer = q.CorrectCharacter });
    }
}

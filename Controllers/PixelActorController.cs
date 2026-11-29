using Filmdle.Data;
using Filmdle.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Controllers;

// Osoba 3 – Zpixelowany Aktor (backend)
public class PixelActorController(DailyService daily, AppDbContext db, IWebHostEnvironment env) : GameController(daily)
{
    public Task<IActionResult> Index(string? day) => GamePage(GameTypes.PixelActor, "Zpixelowany Aktor", "🎭", day);

    // Lista aktorów do podpowiedzi
    public async Task<IActionResult> Actors() =>
        Json(await db.Actors.OrderBy(a => a.FullName).Select(a => new { a.Id, a.FullName }).ToListAsync());

    // Zdjęcie aktora dnia: App_Data/actors/<FullImageHash>.jpg (poza wwwroot, żeby nazwa pliku nie zdradzała odpowiedzi)
    public async Task<IActionResult> Image(string? day)
    {
        var actor = Daily.ResolveDay(day) is DateOnly date ? await Daily.ActorFor(date) : null;
        if (actor == null) return NotFound();

        var folder = Path.Combine(env.ContentRootPath, "App_Data", "actors");
        var photo = Path.Combine(folder, actor.FullImageHash + ".jpg");
        return System.IO.File.Exists(photo)
            ? PhysicalFile(photo, "image/jpeg")
            : PhysicalFile(Path.Combine(folder, "_placeholder.svg"), "image/svg+xml");
    }

    public record GuessRequest(string? Day, int ActorId, int Attempt);

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Guess([FromBody] GuessRequest r)
    {
        var answer = Daily.ResolveDay(r.Day) is DateOnly date ? await Daily.ActorFor(date) : null;
        if (answer == null) return BadRequest();

        bool correct = answer.Id == r.ActorId;
        bool finished = correct || r.Attempt >= GameTypes.MaxAttempts(GameTypes.PixelActor);

        return Json(new
        {
            correct,
            finished,
            answer = finished ? answer.FullName : null,
            movies = finished ? answer.MovieActors.Select(ma => $"{ma.Movie.Title} ({ma.Movie.Year}) – {ma.CharacterName}") : null
        });
    }
}

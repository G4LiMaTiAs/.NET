using Filmdle.Data;
using Filmdle.Models;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Services;

public static class GameTypes
{
    public const string Filmdle = "Filmdle", PixelActor = "PixelActor", Quotes = "Quotes";
    public static readonly string[] All = { Filmdle, PixelActor, Quotes };
    public static int MaxAttempts(string game) => game == Quotes ? 1 : 6;
}

// Zagadka dnia (ta sama dla wszystkich graczy) + zapis wyników
public class DailyService(AppDbContext db)
{
    // Identyfikator bieżącej bazy (ustawiany w Program.cs przy starcie)
    public static string DbStamp { get; set; } = "0";

    static readonly TimeZoneInfo Tz =
        TimeZoneInfo.TryFindSystemTimeZoneById("Europe/Warsaw", out var tz) ? tz : TimeZoneInfo.Local;

    public DateOnly Today => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Tz));

    // ?day= może być tylko "today" (domyślnie) albo "yesterday"
    public DateOnly? ResolveDay(string? day) => day switch
    {
        null or "" or "today" => Today,
        "yesterday" => Today.AddDays(-1),
        _ => null
    };

    // Deterministyczny wybór z listy Id na podstawie daty (salt = inna zagadka w każdej grze)
    static async Task<int> PickId(IQueryable<int> ids, DateOnly date, int salt)
    {
        var list = await ids.OrderBy(id => id).ToListAsync();
        return list.Count == 0 ? 0 : list[(int)((ulong)(date.DayNumber + salt) * 2654435761UL % (ulong)list.Count)];
    }

    public async Task<Movie?> MovieFor(DateOnly date) =>
        await db.Movies.FindAsync(await PickId(db.Movies.Select(m => m.Id), date, 11));

    public async Task<Actor?> ActorFor(DateOnly date)
    {
        int id = await PickId(db.Actors.Select(a => a.Id), date, 23);
        return await db.Actors.Include(a => a.MovieActors).ThenInclude(ma => ma.Movie).FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Quote?> QuoteFor(DateOnly date)
    {
        int id = await PickId(db.Quotes.Select(q => q.Id), date, 37);
        return await db.Quotes.Include(q => q.Movie).FirstOrDefaultAsync(q => q.Id == id);
    }

    // 100 pkt za 1. próbę, potem mniej (min. 10), przegrana = 0
    public static int Score(string game, bool won, int attempts)
    {
        int max = GameTypes.MaxAttempts(game);
        return !won ? 0 : max == 1 ? 100 : Math.Max(10, 100 - (Math.Clamp(attempts, 1, max) - 1) * 90 / (max - 1));
    }

    // Zapisuje wynik i zwraca punkty; jeśli ta zagadka była już zapisana – zwraca wcześniejsze punkty
    public async Task<int> SaveAsync(int userId, string game, DateOnly date, bool won, int attempts)
    {
        var saved = await db.GameHistories.FirstOrDefaultAsync(g => g.UserId == userId && g.GameType == game && g.PuzzleDate == date);
        if (saved != null) return saved.Score;

        int score = Score(game, won, attempts);
        db.GameHistories.Add(new GameHistory { UserId = userId, GameType = game, Score = score, PuzzleDate = date, IsDaily = date == Today });
        await db.SaveChangesAsync();
        return score;
    }

    public Task<List<string>> CompletedAsync(int userId, DateOnly date) =>
        db.GameHistories.Where(g => g.UserId == userId && g.PuzzleDate == date).Select(g => g.GameType).Distinct().ToListAsync();
}

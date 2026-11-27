using System.Security.Claims;
using Filmdle.Data;
using Filmdle.Services;
using Filmdle.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    private readonly DailyService _daily;

    public HomeController(AppDbContext context, DailyService daily)
    {
        _context = context;
        _daily = daily;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userName = User.Identity?.IsAuthenticated == true
            ? User.Identity.Name ?? "Kinomanie"
            : "Wędrowcze z Doliny";

        var today = _daily.Today;
        var completed = new List<string>();

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
        {
            completed = await _daily.CompletedAsync(userId, today);
        }

        var vm = new DashboardViewModel
        {
            WelcomeName = userName,
            ChallengeDate = DateTime.Now,
            SeededMoviesCount = await _context.Movies.CountAsync(),
            SeededActorsCount = await _context.Actors.CountAsync(),
            SeededQuotesCount = await _context.Quotes.CountAsync(),
            DailyStatusText = $"{completed.Count} / 3 Wyzwań Daily ukończonych dzisiaj",
            TodayKey = today.ToString("yyyy-MM-dd"),
            YesterdayKey = today.AddDays(-1).ToString("yyyy-MM-dd"),
            Minigames = new List<MinigameTileViewModel>
            {
                new MinigameTileViewModel
                {
                    Code = "Filmdle",
                    Url = "/Filmdle",
                    CompletedToday = completed.Contains("Filmdle"),
                    Title = "Filmdle",
                    Subtitle = "Klasyczne wyzwanie z klatki i metadanych",
                    IconHtml = "🎬",
                    Description = "Odgadnij dzisiejszy tajemniczy film na podstawie roku produkcji, gatunku, studia, kraju, reżysera i głównej roli.",
                    AccentClass = "tile-gold"
                },
                new MinigameTileViewModel
                {
                    Code = "PixelActor",
                    Url = "/PixelActor",
                    CompletedToday = completed.Contains("PixelActor"),
                    Title = "Zpixelowany Aktor",
                    Subtitle = "Od 16-bitowej mozaiki do pełnego portretu",
                    IconHtml = "🎭",
                    Description = "Rozpoznaj gwiazdę srebrnego ekranu ukrytą za gęstą pikselozą. Każda nietrafiona próba wyostrza portret!",
                    AccentClass = "tile-amethyst"
                },
                new MinigameTileViewModel
                {
                    Code = "Quotes",
                    Url = "/Quotes",
                    CompletedToday = completed.Contains("Quotes"),
                    Title = "Kto to powiedział?",
                    Subtitle = "Kultowe kwestie z sali kinowej",
                    IconHtml = "💬",
                    Description = "Przeczytaj słynny cytat filmowy i wskaż bohatera, który wypowiedział te słowa, spośród czterech podejrzanych.",
                    AccentClass = "tile-crimson"
                }
            }
        };

        return View(vm);
    }

    // Wspólny zapis wyniku wszystkich minigier (wołany przez Core.finish w core.js)
    [HttpPost("/api/results")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveResult([FromBody] ResultRequest r)
    {
        if (!GameTypes.All.Contains(r.GameType) || _daily.ResolveDay(r.Day) is not DateOnly date ||
            r.Attempts < 1 || r.Attempts > GameTypes.MaxAttempts(r.GameType))
            return BadRequest();

        // Gość: tylko liczymy punkty; zalogowany: zapis do bazy
        int score = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId)
            ? await _daily.SaveAsync(userId, r.GameType, date, r.Won, r.Attempts)
            : DailyService.Score(r.GameType, r.Won, r.Attempts);

        return Json(new { score });
    }
}

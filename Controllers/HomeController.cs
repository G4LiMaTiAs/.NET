using System.Security.Claims;
using Filmdle.Data;
using Filmdle.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userName = User.Identity?.IsAuthenticated == true
            ? User.Identity.Name ?? "Kinomanie"
            : "Wędrowcze z Doliny";

        int completedCount = 0;
        var today = DateTime.UtcNow.Date;

        if (User.Identity?.IsAuthenticated == true &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId))
        {
            completedCount = await _context.GameHistories
                .Where(g => g.UserId == userId && g.IsDaily && g.PlayedAt.Date == today)
                .Select(g => g.GameType)
                .Distinct()
                .CountAsync();
        }

        var vm = new DashboardViewModel
        {
            WelcomeName = userName,
            ChallengeDate = DateTime.Now,
            SeededMoviesCount = await _context.Movies.CountAsync(),
            SeededActorsCount = await _context.Actors.CountAsync(),
            SeededQuotesCount = await _context.Quotes.CountAsync(),
            DailyStatusText = $"{completedCount} / 3 Wyzwań Daily ukończonych dzisiaj",
            Minigames = new List<MinigameTileViewModel>
            {
                new MinigameTileViewModel
                {
                    Code = "Filmdle",
                    Title = "Filmdle",
                    Subtitle = "Klasyczne wyzwanie z klatki i metadanych",
                    IconHtml = "🎬",
                    Description = "Odgadnij dzisiejszy tajemniczy film na podstawie roku produkcji, gatunku, studia, kraju, reżysera i głównej roli.",
                    BadgeText = "Dostępne dzisiaj",
                    AccentClass = "tile-gold"
                },
                new MinigameTileViewModel
                {
                    Code = "PixelActor",
                    Title = "Zpixelowany Aktor",
                    Subtitle = "Od 16-bitowej mozaiki do pełnego portretu",
                    IconHtml = "🎭",
                    Description = "Rozpoznaj gwiazdę srebrnego ekranu ukrytą za gęstą pikselozą. Każda nietrafiona próba wyostrza portret!",
                    BadgeText = "Dostępne dzisiaj",
                    AccentClass = "tile-amethyst"
                },
                new MinigameTileViewModel
                {
                    Code = "Quotes",
                    Title = "Kto to powiedział?",
                    Subtitle = "Kultowe kwestie z sali kinowej",
                    IconHtml = "💬",
                    Description = "Przeczytaj słynny cytat filmowy i wskaż bohatera, który wypowiedział te słowa, spośród czterech podejrzanych.",
                    BadgeText = "Dostępne dzisiaj",
                    AccentClass = "tile-crimson"
                }
            }
        };

        return View(vm);
    }
}
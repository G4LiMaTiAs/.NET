using System.Security.Claims;
using Filmdle.Services;
using Filmdle.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Filmdle.Controllers;

// Baza kontrolerów minigier
public abstract class GameController(DailyService daily) : Controller
{
    protected DailyService Daily => daily;

    protected int? UserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    // Strona gry z nagłówkiem (Views/Shared/_GameHeader.cshtml)
    protected async Task<IActionResult> GamePage(string game, string title, string icon, string? day)
    {
        if (Daily.ResolveDay(day) is not DateOnly date) return RedirectToAction("Index", new { day = "today" });

        ViewData["Title"] = title;

        return View(new GamePageViewModel
        {
            GameType = game,
            Title = title,
            Icon = icon,
            Day = date == Daily.Today ? "today" : "yesterday",
            DateKey = date.ToString("yyyy-MM-dd"),
            MaxAttempts = GameTypes.MaxAttempts(game),
            IsAuthenticated = UserId != null,
            Completed = UserId is int id && (await Daily.CompletedAsync(id, date)).Contains(game)
        });
    }
}

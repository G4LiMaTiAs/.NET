using Filmdle.Services;
using Microsoft.AspNetCore.Mvc;

namespace Filmdle.Controllers;

// TODO Osoba 4: podmienić cały plik
public class QuotesController(DailyService daily) : GameController(daily)
{
    public Task<IActionResult> Index(string? day) => GamePage(GameTypes.Quotes, "Kto to powiedział?", "💬", day);
}

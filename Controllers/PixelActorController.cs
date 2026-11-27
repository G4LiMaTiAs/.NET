using Filmdle.Services;
using Microsoft.AspNetCore.Mvc;

namespace Filmdle.Controllers;

// TODO Osoba 3: podmienić cały plik
public class PixelActorController(DailyService daily) : GameController(daily)
{
    public Task<IActionResult> Index(string? day) => GamePage(GameTypes.PixelActor, "Zpixelowany Aktor", "🎭", day);
}

using Filmdle.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
            .Include(m => m.Quotes)
            .ToListAsync();

        ViewBag.UsersCount = await _context.Users.CountAsync();
        ViewBag.MoviesCount = movies.Count;
        ViewBag.ActorsCount = await _context.Actors.CountAsync();
        ViewBag.QuotesCount = await _context.Quotes.CountAsync();

        return View(movies);
    }
}
using System.Security.Claims;
using Filmdle.Services;
using Filmdle.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Filmdle.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            return View(model);
        }

        TempData["SuccessMessage"] = "Konto zostało utworzone! Możesz teraz wejść do kina Filmdle.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Error);
            return View(model);
        }

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            ExpiresUtc = model.RememberMe
                ? DateTimeOffset.UtcNow.AddDays(7)
                : DateTimeOffset.UtcNow.AddHours(4)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            result.Principal,
            authProperties);

        TempData["SuccessMessage"] = $"Witaj ponownie w Filmdle, {result.Principal.Identity?.Name}!";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "Pomyślnie wylogowano. Do zobaczenia na kolejnym seansie!";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _authService.GetUserWithStatsAsync(userId);
        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        var vm = new ProfileViewModel
        {
            Id = user.Id,
            CurrentUsername = user.Username,
            NewUsername = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            TotalGamesPlayed = user.GameHistories.Count,
            TotalScore = user.GameHistories.Sum(g => g.Score)
        };

        return View(vm);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model, string formType)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
        {
            return RedirectToAction(nameof(Login));
        }

        var user = await _authService.GetUserWithStatsAsync(userId);
        if (user == null)
        {
            return RedirectToAction(nameof(Login));
        }

        // Uzupełnienie właściwości tylko-do-odczytu na wypadek ponownego renderowania widoku
        model.Id = user.Id;
        model.CurrentUsername = user.Username;
        model.Email = user.Email;
        model.Role = user.Role;
        model.CreatedAt = user.CreatedAt;
        model.TotalGamesPlayed = user.GameHistories.Count;
        model.TotalScore = user.GameHistories.Sum(g => g.Score);

        if (formType == "UpdateUsername")
        {
            ModelState.Remove(nameof(ProfileViewModel.OldPassword));
            ModelState.Remove(nameof(ProfileViewModel.NewPassword));
            ModelState.Remove(nameof(ProfileViewModel.ConfirmNewPassword));

            if (string.IsNullOrWhiteSpace(model.NewUsername))
            {
                ModelState.AddModelError(nameof(ProfileViewModel.NewUsername), "Podaj nową nazwę użytkownika.");
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var updated = await _authService.UpdateProfileAsync(userId, model.NewUsername);
            if (!updated)
            {
                ModelState.AddModelError(nameof(ProfileViewModel.NewUsername), "Ten nick jest już zajęty przez innego mieszkańca Doliny.");
                return View(model);
            }

            // Odświeżenie ciasteczka z nową nazwą w ClaimsIdentity
            var updatedPrincipal = await _authService.CreatePrincipalForUserIdAsync(userId);
            if (updatedPrincipal != null)
            {
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    updatedPrincipal,
                    new AuthenticationProperties { IsPersistent = true });
            }

            TempData["SuccessMessage"] = "Twoja nazwa użytkownika została pomyślnie zaktualizowana!";
            return RedirectToAction(nameof(Profile));
        }

        if (formType == "ChangePassword")
        {
            ModelState.Remove(nameof(ProfileViewModel.NewUsername));

            if (string.IsNullOrWhiteSpace(model.OldPassword))
            {
                ModelState.AddModelError(nameof(ProfileViewModel.OldPassword), "Podaj obecne hasło.");
            }
            if (string.IsNullOrWhiteSpace(model.NewPassword))
            {
                ModelState.AddModelError(nameof(ProfileViewModel.NewPassword), "Podaj nowe hasło.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var changed = await _authService.ChangePasswordAsync(userId, model.OldPassword!, model.NewPassword!);
            if (!changed)
            {
                ModelState.AddModelError(nameof(ProfileViewModel.OldPassword), "Podane obecne hasło jest nieprawidłowe.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Hasło do Twojego konta zostało bezpiecznie zmienione!";
            return RedirectToAction(nameof(Profile));
        }

        return RedirectToAction(nameof(Profile));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
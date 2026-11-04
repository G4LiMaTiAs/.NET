using System.Security.Claims;
using Filmdle.Data;
using Filmdle.Models;
using Filmdle.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<(bool Success, string Error)> RegisterAsync(RegisterViewModel model)
    {
        var normalizedUsername = model.Username.Trim();
        var normalizedEmail = model.Email.Trim().ToLowerInvariant();

        bool usernameTaken = await _context.Users
            .AnyAsync(u => u.Username.ToLower() == normalizedUsername.ToLower());
        if (usernameTaken)
        {
            return (false, "Wybrana nazwa użytkownika jest już zajęta w Dolinie Filmdle.");
        }

        bool emailTaken = await _context.Users
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail);
        if (emailTaken)
        {
            return (false, "Konto z podanym adresem e-mail już istnieje.");
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            Role = "User",
            AvatarUrl = "/img/avatars/junimo-star.png",
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return (true, string.Empty);
    }

    public async Task<(bool Success, ClaimsPrincipal Principal, string Error)> LoginAsync(LoginViewModel model)
    {
        var input = model.UsernameOrEmail.Trim();

        var user = await _context.Users.FirstOrDefaultAsync(u =>
            u.Username.ToLower() == input.ToLower() ||
            u.Email.ToLower() == input.ToLower());

        if (user == null)
        {
            return (false, new ClaimsPrincipal(), "Nieprawidłowy login/e-mail lub hasło.");
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return (false, new ClaimsPrincipal(), "Nieprawidłowy login/e-mail lub hasło.");
        }

        var principal = BuildClaimsPrincipal(user);
        return (true, principal, string.Empty);
    }

    public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, oldPassword);
        if (verification == PasswordVerificationResult.Failed)
        {
            return false;
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateProfileAsync(int userId, string newUsername)
    {
        if (string.IsNullOrWhiteSpace(newUsername))
        {
            return false;
        }

        var trimmed = newUsername.Trim();
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        bool exists = await _context.Users
            .AnyAsync(u => u.Id != userId && u.Username.ToLower() == trimmed.ToLower());
        if (exists)
        {
            return false;
        }

        user.Username = trimmed;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<User?> GetUserWithStatsAsync(int userId)
    {
        return await _context.Users
            .Include(u => u.GameHistories)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<ClaimsPrincipal?> CreatePrincipalForUserIdAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        return user == null ? null : BuildClaimsPrincipal(user);
    }

    private static ClaimsPrincipal BuildClaimsPrincipal(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }
}
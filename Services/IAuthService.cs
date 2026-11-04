using System.Security.Claims;
using Filmdle.Models;
using Filmdle.ViewModels;

namespace Filmdle.Services;

public interface IAuthService
{
    Task<(bool Success, string Error)> RegisterAsync(RegisterViewModel model);
    Task<(bool Success, ClaimsPrincipal Principal, string Error)> LoginAsync(LoginViewModel model);
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task<bool> UpdateProfileAsync(int userId, string newUsername);

    // Metody pomocnicze dla kontrolera profilu i odświeżania sesji
    Task<User?> GetUserWithStatsAsync(int userId);
    Task<ClaimsPrincipal?> CreatePrincipalForUserIdAsync(int userId);
}
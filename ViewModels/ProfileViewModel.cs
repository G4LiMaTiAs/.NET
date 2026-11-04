using System.ComponentModel.DataAnnotations;

namespace Filmdle.ViewModels;

public class ProfileViewModel
{
    public int Id { get; set; }
    public string CurrentUsername { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TotalGamesPlayed { get; set; }
    public int TotalScore { get; set; }

    // Sekcja edycji nicku
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Nowy nick musi mieć od 3 do 30 znaków.")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Nick może zawierać tylko litery, cyfry i podkreślnik.")]
    [Display(Name = "Nowa nazwa użytkownika")]
    public string? NewUsername { get; set; }

    // Sekcja zmiany hasła
    [DataType(DataType.Password)]
    [Display(Name = "Obecne hasło")]
    public string? OldPassword { get; set; }

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Nowe hasło musi mieć minimum 6 znaków.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Hasło musi zawierać małą literę, wielką literę oraz cyfrę.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nowe hasło")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Nowe hasła nie są identyczne.")]
    [Display(Name = "Powtórz nowe hasło")]
    public string? ConfirmNewPassword { get; set; }
}
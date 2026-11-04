using System.ComponentModel.DataAnnotations;

namespace Filmdle.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Nazwa użytkownika jest wymagana.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Nick musi mieć od 3 do 30 znaków.")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Nick może zawierać tylko litery, cyfry i podkreślnik.")]
    [Display(Name = "Nazwa użytkownika (Nick)")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    [Display(Name = "Adres e-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasło jest wymagane.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi składać się z co najmniej 6 znaków.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Hasło musi zawierać małą literę, wielką literę oraz cyfrę.")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Potwierdzenie hasła jest wymagane.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Hasła nie są identyczne.")]
    [Display(Name = "Powtórz hasło")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
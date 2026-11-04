using System.ComponentModel.DataAnnotations;

namespace Filmdle.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Podaj nazwę użytkownika lub e-mail.")]
    [Display(Name = "Login lub E-mail")]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Podaj hasło.")]
    [DataType(DataType.Password)]
    [Display(Name = "Hasło")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Zapamiętaj moją sesję w kinie")]
    public bool RememberMe { get; set; } = true;
}
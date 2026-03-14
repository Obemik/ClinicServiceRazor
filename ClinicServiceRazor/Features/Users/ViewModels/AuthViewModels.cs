using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Users.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Логін обов'язковий")]
    [StringLength(50)]
    public string Login { get; set; } = null!;

    [Required(ErrorMessage = "Пароль обов'язковий")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Логін обов'язковий")]
    [StringLength(50)]
    public string Login { get; set; } = null!;

    [Required(ErrorMessage = "Email обов'язковий")]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Пароль обов'язковий")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Підтвердження обов'язкове")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не співпадають.")]
    public string ConfirmPassword { get; set; } = null!;
}
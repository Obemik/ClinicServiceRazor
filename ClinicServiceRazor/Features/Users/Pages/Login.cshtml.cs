using ClinicServiceRazor.Features.Users.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Users.Pages;

public class Login : PageModel
{
    private readonly UserService _userService;
    public Login(UserService userService) { _userService = userService; }

    [BindProperty]
    [Required]
    public string LoginField { get; set; } = null!;

    [BindProperty]
    [Required]
    public string PasswordField { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        Console.WriteLine($">>> LoginField: {LoginField}");
        Console.WriteLine($">>> PasswordField: {PasswordField}");
        Console.WriteLine($">>> ModelState: {ModelState.IsValid}");

        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        {
            Console.WriteLine($">>> Error: {error.ErrorMessage}");
        }

        if (!ModelState.IsValid) return Page();

        var user = await _userService.AuthenticateAsync(LoginField, PasswordField);
        Console.WriteLine($">>> User: {user?.Login ?? "null"}");

        if (user == null)
        {
            ErrorMessage = "Невірний логін або пароль.";
            return Page();
        }

        HttpContext.Session.Set("UserId", BitConverter.GetBytes(user.Id));
        Console.WriteLine($">>> Session set for userId: {user.Id}");
        return Redirect("/Patients");
    }
}
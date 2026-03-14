using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Users.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Users.Pages;

public class Register : PageModel
{
    private readonly UserService _userService;
    private readonly AppDbContext _db;

    public Register(UserService userService, AppDbContext db)
    {
        _userService = userService;
        _db = db;
    }

    [BindProperty]
    [Required]
    public string LoginField { get; set; } = null!;

    [BindProperty]
    [Required]
    [EmailAddress]
    public string EmailField { get; set; } = null!;

    [BindProperty]
    [Required]
    public string PasswordField { get; set; } = null!;

    [BindProperty]
    [Required]
    [Compare("PasswordField", ErrorMessage = "Паролі не співпадають.")]
    public string ConfirmPasswordField { get; set; } = null!;

    public string? ErrorMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        Console.WriteLine($">>> Register LoginField: {LoginField}");
        Console.WriteLine($">>> Register PasswordField: {PasswordField}");
        Console.WriteLine($">>> Register EmailField: {EmailField}");
        Console.WriteLine($">>> Register ModelState: {ModelState.IsValid}");

        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
        {
            Console.WriteLine($">>> Register Error: {error.ErrorMessage}");
        }

        if (!ModelState.IsValid) return Page();

        var role = _db.Roles.FirstOrDefault(r => r.Name == "user");
        var status = _db.Statuses.FirstOrDefault(s => s.Name == "active");

        if (role == null || status == null)
        {
            ErrorMessage = "Системна помилка: не знайдено ролі або статусу.";
            return Page();
        }

        if (_db.Users.Any(u => u.Login == LoginField))
        {
            ErrorMessage = "Логін вже зайнятий.";
            return Page();
        }

        var newUser = await _userService.RegisterAsync(LoginField, PasswordField, EmailField, role.Id, status.Id);
        Console.WriteLine($">>> Registered user id: {newUser?.Id}, hash: {PasswordHelper.ComputeHash(PasswordField)}");
    
        return Redirect("/Index");
    }
}
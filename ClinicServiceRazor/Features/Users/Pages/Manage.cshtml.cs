using ClinicServiceRazor.Features.Users.Models;
using ClinicServiceRazor.Features.Users.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Users.Pages;

public class Manage : PageModel
{
    private readonly UserService _userService;
    public Manage(UserService userService) { _userService = userService; }

    public List<User> Users { get; set; } = new();

    public async Task OnGetAsync() => Users = await _userService.GetAllUsersAsync();

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _userService.DeleteUserAsync(id);
        return RedirectToPage();
    }
}
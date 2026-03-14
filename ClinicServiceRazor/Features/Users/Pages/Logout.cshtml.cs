using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Users.Pages;

public class Logout : PageModel
{
    public IActionResult OnPost()
    {
        HttpContext.Session.Clear();
        return Redirect("/Index");
    }
}
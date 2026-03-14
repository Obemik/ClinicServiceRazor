using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Patients.Models;
using ClinicServiceRazor.Features.Patients.ViewModels;
using ClinicServiceRazor.Features.Users.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.Patients.Pages;

public class Index : PageModel
{
    private readonly AppDbContext _db;
    public Index(AppDbContext db) { _db = db; }

    [BindProperty]
    public PatientViewModel NewPatient { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public Patient? MyPatient { get; set; }

    public void OnGet()
    {
        var currentUser = HttpContext.Items["User"] as User;
        var isAdmin = currentUser != null &&
            string.Equals(currentUser.Role.Name, "admin", StringComparison.OrdinalIgnoreCase);

        if (isAdmin)
            Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
        else
        {
            Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
            MyPatient = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
        }
    }

    public IActionResult OnPost()
    {
        var currentUser = HttpContext.Items["User"] as User;
        var isAdmin = currentUser != null &&
            string.Equals(currentUser.Role.Name, "admin", StringComparison.OrdinalIgnoreCase);

        if (!ModelState.IsValid)
        {
            Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
            if (!isAdmin)
                MyPatient = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
            return Page();
        }

        if (!isAdmin)
        {
            var existing = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
            if (existing != null)
            {
                MyPatient = existing;
                Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
                ModelState.AddModelError("", "Ви вже маєте профіль пацієнта.");
                return Page();
            }
        }

        var patient = new Patient
        {
            Surname = NewPatient.Surname,
            FirstName = NewPatient.FirstName,
            Patronymic = NewPatient.Patronymic,
            Email = NewPatient.Email,
            PhoneNumber = NewPatient.PhoneNumber,
            BirthDate = NewPatient.BirthDate,
            Gender = NewPatient.Gender,
            InsuranceNumber = NewPatient.InsuranceNumber,
            UserId = isAdmin ? null : currentUser!.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Patients.Add(patient);
        _db.SaveChanges();
        return RedirectToPage();
    }
}
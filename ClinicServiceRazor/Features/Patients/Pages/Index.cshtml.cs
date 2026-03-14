using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Patients.Models;
using ClinicServiceRazor.Features.Patients.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Patients.Pages;

public class Index : PageModel
{
    private readonly AppDbContext _db;
    public Index(AppDbContext db) { _db = db; }

    [BindProperty]
    public PatientViewModel NewPatient { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();

    public void OnGet()
    {
        Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Patients = _db.Patients.OrderByDescending(p => p.CreatedAt).ToList();
            return Page();
        }
        _db.Patients.Add(new Patient
        {
            Surname = NewPatient.Surname,
            FirstName = NewPatient.FirstName,
            Patronymic = NewPatient.Patronymic,
            Email = NewPatient.Email,
            PhoneNumber = NewPatient.PhoneNumber,
            BirthDate = NewPatient.BirthDate,
            Gender = NewPatient.Gender,
            InsuranceNumber = NewPatient.InsuranceNumber,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToPage();
    }
}
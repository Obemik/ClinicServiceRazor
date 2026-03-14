using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Patients.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.Patients.Pages;

public class Details : PageModel
{
    private readonly AppDbContext _db;
    public Details(AppDbContext db) { _db = db; }

    [BindProperty]
    public PatientViewModel EditPatient { get; set; } = new();

    public void OnGet(int id)
    {
        var p = _db.Patients.FirstOrDefault(x => x.Id == id);
        if (p == null) return;
        EditPatient = new PatientViewModel
        {
            Surname = p.Surname, FirstName = p.FirstName, Patronymic = p.Patronymic,
            Email = p.Email, PhoneNumber = p.PhoneNumber, BirthDate = p.BirthDate,
            Gender = p.Gender, InsuranceNumber = p.InsuranceNumber
        };
    }

    public IActionResult OnPost(int id)
    {
        if (!ModelState.IsValid) return Page();
        var patient = _db.Patients.FirstOrDefault(p => p.Id == id);
        if (patient == null) return NotFound();

        patient.Surname = EditPatient.Surname;
        patient.FirstName = EditPatient.FirstName;
        patient.Patronymic = EditPatient.Patronymic;
        patient.Email = EditPatient.Email;
        patient.PhoneNumber = EditPatient.PhoneNumber;
        patient.BirthDate = EditPatient.BirthDate;
        patient.Gender = EditPatient.Gender;
        patient.InsuranceNumber = EditPatient.InsuranceNumber;
        patient.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
        return RedirectToPage("./Details", new { id });
    }

    public IActionResult OnPostDelete(int id)
    {
        var patient = _db.Patients
            .Include(p => p.Appointments).Include(p => p.MedicalRecords)
            .FirstOrDefault(p => p.Id == id);
        if (patient != null) { _db.Patients.Remove(patient); _db.SaveChanges(); }
        return RedirectToPage("./Index");
    }
}
using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Doctors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Doctors.Pages;

public class Diagnoses : PageModel
{
    private readonly AppDbContext _db;
    public Diagnoses(AppDbContext db) { _db = db; }

    [BindProperty]
    public DiagnosisViewModel NewDiagnosis { get; set; } = new();
    public List<Diagnosis> DiagnosisList { get; set; } = new();

    public void OnGet() => DiagnosisList = _db.Diagnoses.OrderBy(d => d.Name).ToList();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) { DiagnosisList = _db.Diagnoses.OrderBy(d => d.Name).ToList(); return Page(); }
        _db.Diagnoses.Add(new Diagnosis { Name = NewDiagnosis.Name, IcdCode = NewDiagnosis.IcdCode, Description = NewDiagnosis.Description, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        var d = _db.Diagnoses.FirstOrDefault(x => x.Id == id);
        if (d != null) { _db.Diagnoses.Remove(d); _db.SaveChanges(); }
        return RedirectToPage();
    }
}
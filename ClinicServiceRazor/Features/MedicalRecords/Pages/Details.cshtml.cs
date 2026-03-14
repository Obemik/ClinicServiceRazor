using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.MedicalRecords.ViewModels;
using ClinicServiceRazor.Features.Patients.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.MedicalRecords.Pages;

public class Details : PageModel
{
    private readonly AppDbContext _db;
    public Details(AppDbContext db) { _db = db; }

    [BindProperty]
    public MedicalRecordViewModel EditRecord { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Diagnosis> Diagnoses { get; set; } = new();

    public void OnGet(int id)
    {
        LoadLists();
        var r = _db.MedicalRecords.FirstOrDefault(x => x.Id == id);
        if (r == null) return;
        EditRecord = new MedicalRecordViewModel
        {
            Description = r.Description, RecordDate = r.RecordDate,
            PatientId = r.PatientId, DoctorId = r.DoctorId, DiagnosisId = r.DiagnosisId
        };
    }

    private void LoadLists()
    {
        Patients = _db.Patients.OrderBy(p => p.Surname).ToList();
        Doctors = _db.Doctors.OrderBy(d => d.Surname).ToList();
        Diagnoses = _db.Diagnoses.OrderBy(d => d.Name).ToList();
    }

    public IActionResult OnPost(int id)
    {
        LoadLists();
        if (!ModelState.IsValid) return Page();
        var record = _db.MedicalRecords.FirstOrDefault(r => r.Id == id);
        if (record == null) return NotFound();
        record.Description = EditRecord.Description;
        record.RecordDate = DateTime.SpecifyKind(EditRecord.RecordDate, DateTimeKind.Utc);
        record.PatientId = EditRecord.PatientId; record.DoctorId = EditRecord.DoctorId;
        record.DiagnosisId = EditRecord.DiagnosisId; record.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
        return RedirectToPage("./Details", new { id });
    }

    public IActionResult OnPostDelete(int id)
    {
        var r = _db.MedicalRecords.FirstOrDefault(x => x.Id == id);
        if (r != null) { _db.MedicalRecords.Remove(r); _db.SaveChanges(); }
        return RedirectToPage("./Index");
    }
}
using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.MedicalRecords.ViewModels;
using ClinicServiceRazor.Features.Patients.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.MedicalRecords.Pages;

public class Index : PageModel
{
    private readonly AppDbContext _db;
    public Index(AppDbContext db) { _db = db; }

    [BindProperty]
    public MedicalRecordViewModel NewRecord { get; set; } = new();
    public List<MedicalRecord> Records { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Diagnosis> Diagnoses { get; set; } = new();

    public void OnGet() => LoadData();

    private void LoadData()
    {
        Records = _db.MedicalRecords.Include(r => r.Patient).Include(r => r.Doctor)
            .Include(r => r.Diagnosis).OrderByDescending(r => r.RecordDate).ToList();
        Patients = _db.Patients.OrderBy(p => p.Surname).ToList();
        Doctors = _db.Doctors.OrderBy(d => d.Surname).ToList();
        Diagnoses = _db.Diagnoses.OrderBy(d => d.Name).ToList();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) { LoadData(); return Page(); }
        _db.MedicalRecords.Add(new MedicalRecord
        {
            Description = NewRecord.Description,
            RecordDate = DateTime.SpecifyKind(NewRecord.RecordDate, DateTimeKind.Utc),
            PatientId = NewRecord.PatientId, DoctorId = NewRecord.DoctorId,
            DiagnosisId = NewRecord.DiagnosisId,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToPage();
    }
}
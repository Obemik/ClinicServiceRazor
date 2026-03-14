using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Appointments.ViewModels;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Patients.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.Appointments.Pages;

public class Index : PageModel
{
    private readonly AppDbContext _db;
    public Index(AppDbContext db) { _db = db; }

    [BindProperty]
    public AppointmentViewModel NewAppointment { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();

    public void OnGet() => LoadData();

    private void LoadData()
    {
        Appointments = _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor)
            .OrderByDescending(a => a.ScheduledAt).ToList();
        Patients = _db.Patients.OrderBy(p => p.Surname).ToList();
        Doctors = _db.Doctors.OrderBy(d => d.Surname).ToList();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) { LoadData(); return Page(); }
        _db.Appointments.Add(new Appointment
        {
            ScheduledAt = DateTime.SpecifyKind(NewAppointment.ScheduledAt, DateTimeKind.Utc),
            Status = NewAppointment.Status, Notes = NewAppointment.Notes,
            PatientId = NewAppointment.PatientId, DoctorId = NewAppointment.DoctorId,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToPage();
    }
}
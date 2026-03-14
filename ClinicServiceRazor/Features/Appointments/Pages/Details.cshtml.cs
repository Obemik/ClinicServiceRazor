using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Appointments.ViewModels;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Patients.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Appointments.Pages;

public class Details : PageModel
{
    private readonly AppDbContext _db;
    public Details(AppDbContext db) { _db = db; }

    [BindProperty]
    public AppointmentViewModel EditAppointment { get; set; } = new();
    public List<Patient> Patients { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();

    public void OnGet(int id)
    {
        LoadLists();
        var a = _db.Appointments.FirstOrDefault(x => x.Id == id);
        if (a == null) return;
        EditAppointment = new AppointmentViewModel
        {
            ScheduledAt = a.ScheduledAt, Status = a.Status,
            Notes = a.Notes, PatientId = a.PatientId, DoctorId = a.DoctorId
        };
    }

    private void LoadLists()
    {
        Patients = _db.Patients.OrderBy(p => p.Surname).ToList();
        Doctors = _db.Doctors.OrderBy(d => d.Surname).ToList();
    }

    public IActionResult OnPost(int id)
    {
        LoadLists();
        if (!ModelState.IsValid) return Page();
        var appt = _db.Appointments.FirstOrDefault(a => a.Id == id);
        if (appt == null) return NotFound();
        appt.ScheduledAt = DateTime.SpecifyKind(EditAppointment.ScheduledAt, DateTimeKind.Utc);
        appt.Status = EditAppointment.Status; appt.Notes = EditAppointment.Notes;
        appt.PatientId = EditAppointment.PatientId; appt.DoctorId = EditAppointment.DoctorId;
        appt.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
        return RedirectToPage("./Details", new { id });
    }

    public IActionResult OnPostDelete(int id)
    {
        var appt = _db.Appointments.FirstOrDefault(a => a.Id == id);
        if (appt != null) { _db.Appointments.Remove(appt); _db.SaveChanges(); }
        return RedirectToPage("./Index");
    }
}
using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Appointments.ViewModels;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Patients.Models;
using ClinicServiceRazor.Features.Users.Models;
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
    public bool HasPatientProfile { get; set; }

    public void OnGet()
    {
        var currentUser = HttpContext.Items["User"] as User;
        var isAdmin = currentUser != null &&
            string.Equals(currentUser.Role.Name, "admin", StringComparison.OrdinalIgnoreCase);
        LoadData(currentUser, isAdmin);
    }

    private void LoadData(User? currentUser, bool isAdmin)
    {
        if (isAdmin)
        {
            Appointments = _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor)
                .OrderByDescending(a => a.ScheduledAt).ToList();
            Patients = _db.Patients.OrderBy(p => p.Surname).ToList();
        }
        else
        {
            var myPatient = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
            HasPatientProfile = myPatient != null;
            if (myPatient != null)
            {
                Appointments = _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor)
                    .Where(a => a.PatientId == myPatient.Id)
                    .OrderByDescending(a => a.ScheduledAt).ToList();
                Patients = new List<Patient> { myPatient };
            }
        }
        Doctors = _db.Doctors.OrderBy(d => d.Surname).ToList();
    }

    public IActionResult OnPost()
    {
        var currentUser = HttpContext.Items["User"] as User;
        var isAdmin = currentUser != null &&
            string.Equals(currentUser.Role.Name, "admin", StringComparison.OrdinalIgnoreCase);

        if (!isAdmin)
        {
            var myPatient = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
            if (myPatient == null)
            {
                LoadData(currentUser, false);
                ModelState.AddModelError("", "Спочатку створіть профіль пацієнта.");
                return Page();
            }
            NewAppointment.PatientId = myPatient.Id;
            NewAppointment.Status = AppointmentStatus.Scheduled;
        }

        if (!ModelState.IsValid) { LoadData(currentUser, isAdmin); return Page(); }

        _db.Appointments.Add(new Appointment
        {
            ScheduledAt = DateTime.SpecifyKind(NewAppointment.ScheduledAt, DateTimeKind.Utc),
            Status = NewAppointment.Status,
            Notes = NewAppointment.Notes,
            PatientId = NewAppointment.PatientId,
            DoctorId = NewAppointment.DoctorId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        var currentUser = HttpContext.Items["User"] as User;
        var isAdmin = currentUser != null &&
            string.Equals(currentUser.Role.Name, "admin", StringComparison.OrdinalIgnoreCase);

        var appt = _db.Appointments.Include(a => a.Patient).FirstOrDefault(a => a.Id == id);
        if (appt == null) return NotFound();

        if (!isAdmin)
        {
            var myPatient = _db.Patients.FirstOrDefault(p => p.UserId == currentUser!.Id);
            if (myPatient == null || appt.PatientId != myPatient.Id)
                return Forbid();
        }

        _db.Appointments.Remove(appt);
        _db.SaveChanges();
        return RedirectToPage();
    }
}
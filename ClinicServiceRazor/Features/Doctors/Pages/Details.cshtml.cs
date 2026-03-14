using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Doctors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.Doctors.Pages;

public class Details : PageModel
{
    private readonly AppDbContext _db;
    public Details(AppDbContext db) { _db = db; }

    [BindProperty]
    public DoctorViewModel EditDoctor { get; set; } = new();
    public List<Department> Departments { get; set; } = new();

    public void OnGet(int id)
    {
        Departments = _db.Departments.OrderBy(d => d.Name).ToList();
        var doc = _db.Doctors.FirstOrDefault(d => d.Id == id);
        if (doc == null) return;
        EditDoctor = new DoctorViewModel
        {
            Surname = doc.Surname, FirstName = doc.FirstName, Patronymic = doc.Patronymic,
            Email = doc.Email, Specialization = doc.Specialization,
            LicenseNumber = doc.LicenseNumber, DepartmentId = doc.DepartmentId
        };
    }

    public IActionResult OnPost(int id)
    {
        Departments = _db.Departments.OrderBy(d => d.Name).ToList();
        if (!ModelState.IsValid) return Page();
        var doc = _db.Doctors.FirstOrDefault(d => d.Id == id);
        if (doc == null) return NotFound();
        doc.Surname = EditDoctor.Surname; doc.FirstName = EditDoctor.FirstName;
        doc.Patronymic = EditDoctor.Patronymic; doc.Email = EditDoctor.Email;
        doc.Specialization = EditDoctor.Specialization; doc.LicenseNumber = EditDoctor.LicenseNumber;
        doc.DepartmentId = EditDoctor.DepartmentId; doc.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();
        return RedirectToPage("./Details", new { id });
    }

    public IActionResult OnPostDelete(int id)
    {
        var doc = _db.Doctors.Include(d => d.Appointments).Include(d => d.MedicalRecords)
            .FirstOrDefault(d => d.Id == id);
        if (doc != null) { _db.Doctors.Remove(doc); _db.SaveChanges(); }
        return RedirectToPage("./Index");
    }
}
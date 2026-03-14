using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Doctors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicServiceRazor.Features.Doctors.Pages;

public class Index : PageModel
{
    private readonly AppDbContext _db;
    public Index(AppDbContext db) { _db = db; }

    [BindProperty]
    public DoctorViewModel NewDoctor { get; set; } = new();
    public List<Doctor> Doctors { get; set; } = new();
    public List<Department> Departments { get; set; } = new();

    public void OnGet()
    {
        Doctors = _db.Doctors.Include(d => d.Department).OrderByDescending(d => d.CreatedAt).ToList();
        Departments = _db.Departments.OrderBy(d => d.Name).ToList();
    }

    public IActionResult OnPost()
    {
        Departments = _db.Departments.OrderBy(d => d.Name).ToList();
        if (!ModelState.IsValid)
        {
            Doctors = _db.Doctors.Include(d => d.Department).OrderByDescending(d => d.CreatedAt).ToList();
            return Page();
        }
        _db.Doctors.Add(new Doctor
        {
            Surname = NewDoctor.Surname, FirstName = NewDoctor.FirstName,
            Patronymic = NewDoctor.Patronymic, Email = NewDoctor.Email,
            Specialization = NewDoctor.Specialization, LicenseNumber = NewDoctor.LicenseNumber,
            DepartmentId = NewDoctor.DepartmentId,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToPage();
    }
}
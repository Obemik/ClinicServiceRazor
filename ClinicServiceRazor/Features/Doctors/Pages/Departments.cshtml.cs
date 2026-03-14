using ClinicServiceRazor.Data;
using ClinicServiceRazor.Features.Doctors.Models;
using ClinicServiceRazor.Features.Doctors.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicServiceRazor.Features.Doctors.Pages;

public class Departments : PageModel
{
    private readonly AppDbContext _db;
    public Departments(AppDbContext db) { _db = db; }

    [BindProperty]
    public DepartmentViewModel NewDepartment { get; set; } = new();
    public List<Department> DepartmentList { get; set; } = new();

    public void OnGet() => DepartmentList = _db.Departments.OrderBy(d => d.Name).ToList();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) { DepartmentList = _db.Departments.OrderBy(d => d.Name).ToList(); return Page(); }
        _db.Departments.Add(new Department { Name = NewDepartment.Name, Description = NewDepartment.Description, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
        _db.SaveChanges();
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        var dept = _db.Departments.FirstOrDefault(d => d.Id == id);
        if (dept != null) { _db.Departments.Remove(dept); _db.SaveChanges(); }
        return RedirectToPage();
    }
}
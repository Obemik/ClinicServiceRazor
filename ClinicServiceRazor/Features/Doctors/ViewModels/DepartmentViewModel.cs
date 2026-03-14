using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Doctors.ViewModels;

public class DepartmentViewModel
{
    [Required(ErrorMessage = "Назва обов'язкова")][MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }
}
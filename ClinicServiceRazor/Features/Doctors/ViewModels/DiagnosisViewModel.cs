using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Doctors.ViewModels;

public class DiagnosisViewModel
{
    [Required(ErrorMessage = "Назва обов'язкова")][MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(20)]
    public string? IcdCode { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
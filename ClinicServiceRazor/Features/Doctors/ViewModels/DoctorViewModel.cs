using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.Doctors.ViewModels;

public class DoctorViewModel
{
    [Required(ErrorMessage = "Прізвище обов'язкове")][MaxLength(50)]
    public string Surname { get; set; } = null!;

    [Required(ErrorMessage = "Ім'я обов'язкове")][MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [MaxLength(50)]
    public string? Patronymic { get; set; }

    [Required(ErrorMessage = "Email обов'язковий")][EmailAddress][MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Спеціалізація обов'язкова")][MaxLength(100)]
    public string Specialization { get; set; } = null!;

    [MaxLength(20)]
    public string? LicenseNumber { get; set; }

    [Required(ErrorMessage = "Відділення обов'язкове")]
    public int DepartmentId { get; set; }
}
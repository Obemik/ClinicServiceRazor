using System.ComponentModel.DataAnnotations;
using ClinicServiceRazor.Features.Patients.Models;

namespace ClinicServiceRazor.Features.Patients.ViewModels;

public class PatientViewModel
{
    [Required(ErrorMessage = "Прізвище обов'язкове")][MaxLength(50)]
    public string Surname { get; set; } = null!;

    [Required(ErrorMessage = "Ім'я обов'язкове")][MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [MaxLength(50)]
    public string? Patronymic { get; set; }

    [Required(ErrorMessage = "Email обов'язковий")][EmailAddress][MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Телефон обов'язковий")][MaxLength(20)]
    public string PhoneNumber { get; set; } = null!;

    public DateOnly BirthDate { get; set; }
    public Gender Gender { get; set; }

    [MaxLength(20)]
    public string? InsuranceNumber { get; set; }
}
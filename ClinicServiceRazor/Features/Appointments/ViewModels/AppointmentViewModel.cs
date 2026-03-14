using System.ComponentModel.DataAnnotations;
using ClinicServiceRazor.Features.Patients.Models;

namespace ClinicServiceRazor.Features.Appointments.ViewModels;

public class AppointmentViewModel
{
    [Required(ErrorMessage = "Дата обов'язкова")]
    public DateTime ScheduledAt { get; set; }

    public AppointmentStatus Status { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "Пацієнт обов'язковий")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Лікар обов'язковий")]
    public int DoctorId { get; set; }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicServiceRazor.Features.Doctors.Models;

namespace ClinicServiceRazor.Features.Patients.Models;

public class Appointment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime ScheduledAt { get; set; }

    public AppointmentStatus Status { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public override string ToString() =>
        $"Appointment #{Id}: Patient {PatientId}, Doctor {DoctorId}, {ScheduledAt:g}, Status: {Status}";
}

public enum AppointmentStatus { Scheduled, Completed, Cancelled, NoShow }
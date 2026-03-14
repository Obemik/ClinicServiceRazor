using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicServiceRazor.Features.Doctors.Models;

namespace ClinicServiceRazor.Features.Patients.Models;

public class MedicalRecord
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(1000)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime RecordDate { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public int DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public int DiagnosisId { get; set; }
    public Diagnosis Diagnosis { get; set; } = null!;

    public override string ToString() =>
        $"Record #{Id}: Patient {PatientId}, Date: {RecordDate:d}, Diagnosis: {DiagnosisId}";
}
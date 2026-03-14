using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicServiceRazor.Features.Patients.Models;

namespace ClinicServiceRazor.Features.Doctors.Models;

public class Diagnosis
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(100)][Column(TypeName = "varchar(100)")]
    public string Name { get; set; } = null!;

    [MaxLength(20)][Column(TypeName = "varchar(20)")]
    public string? IcdCode { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public override string ToString() => $"Diagnosis #{Id}: {Name} ({IcdCode})";
}
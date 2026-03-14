using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicServiceRazor.Features.Patients.Models;

namespace ClinicServiceRazor.Features.Doctors.Models;

public class Doctor
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(50)][Column(TypeName = "varchar(50)")]
    public string Surname { get; set; } = null!;

    [Required][MaxLength(50)][Column(TypeName = "varchar(50)")]
    public string FirstName { get; set; } = null!;

    [MaxLength(50)][Column(TypeName = "varchar(50)")]
    public string? Patronymic { get; set; }

    [Required][MaxLength(100)][DataType(DataType.EmailAddress)][Column(TypeName = "varchar(100)")]
    public string Email { get; set; } = null!;

    [Required][MaxLength(100)][Column(TypeName = "varchar(100)")]
    public string Specialization { get; set; } = null!;

    [MaxLength(20)][Column(TypeName = "varchar(20)")]
    public string? LicenseNumber { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public override string ToString() =>
        $"Doctor #{Id}: {Surname} {FirstName}, Specialization: {Specialization}";
}
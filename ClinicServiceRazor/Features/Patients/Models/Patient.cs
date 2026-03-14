using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ClinicServiceRazor.Features.Users.Models;

namespace ClinicServiceRazor.Features.Patients.Models;

public class Patient
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(50)][DataType(DataType.Text)]
    public string Surname { get; set; } = null!;

    [Required][MaxLength(50)][DataType(DataType.Text)]
    public string FirstName { get; set; } = null!;

    [MaxLength(50)]
    public string? Patronymic { get; set; }

    [Required][MaxLength(100)][DataType(DataType.EmailAddress)]
    public string Email { get; set; } = null!;

    [Required][MaxLength(20)][Column(TypeName = "varchar(20)")]
    public string PhoneNumber { get; set; } = null!;

    public DateOnly BirthDate { get; set; }
    public Gender Gender { get; set; }

    [MaxLength(20)]
    public string? InsuranceNumber { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public override string ToString() =>
        $"Patient #{Id}: {Surname} {FirstName} {Patronymic}, Email: {Email}, Born: {BirthDate}";
}

public enum Gender { Male, Female, Other }
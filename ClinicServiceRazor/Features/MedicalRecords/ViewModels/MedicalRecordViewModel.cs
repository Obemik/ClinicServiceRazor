using System.ComponentModel.DataAnnotations;

namespace ClinicServiceRazor.Features.MedicalRecords.ViewModels;

public class MedicalRecordViewModel
{
    [Required(ErrorMessage = "Опис обов'язковий")][MaxLength(1000)]
    public string Description { get; set; } = null!;

    [Required]
    public DateTime RecordDate { get; set; }

    [Required(ErrorMessage = "Пацієнт обов'язковий")]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Лікар обов'язковий")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Діагноз обов'язковий")]
    public int DiagnosisId { get; set; }
}
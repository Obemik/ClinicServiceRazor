using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicServiceRazor.Features.Users.Models;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(50)][Column(TypeName = "varchar(50)")]
    public string Login { get; set; } = null!;

    [Required][MaxLength(255)][Column(TypeName = "varchar(255)")]
    public string Password { get; set; } = null!;

    [Required][MaxLength(100)][Column(TypeName = "varchar(100)")]
    [DataType(DataType.EmailAddress)]
    public string Email { get; set; } = null!;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime UpdatedAt { get; set; }

    public int StatusId { get; set; }
    public Status Status { get; set; } = null!;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public override string ToString() => $"User #{Id}: {Login}, Role: {Role?.Name}";
}
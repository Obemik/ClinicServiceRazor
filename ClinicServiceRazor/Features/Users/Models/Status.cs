using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicServiceRazor.Features.Users.Models;

public class Status
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required][MaxLength(50)][Column(TypeName = "varchar(50)")]
    public string Name { get; set; } = null!;

    public ICollection<User> Users { get; set; } = new List<User>();

    public override string ToString() => $"Status #{Id}: {Name}";
}
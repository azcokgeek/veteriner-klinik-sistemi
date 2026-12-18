using System.ComponentModel.DataAnnotations;
using veteriner_klinik_sistemi.Models.Identity;

namespace veteriner_klinik_sistemi.Models.Entities;

public class Veterinarian
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Biography { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public ICollection<VeterinarianWorkingHour> WorkingHours { get; set; }
    = new List<VeterinarianWorkingHour>();
}
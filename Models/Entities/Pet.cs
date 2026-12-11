using System.ComponentModel.DataAnnotations;
using veteriner_klinik_sistemi.Models.Identity;

namespace veteriner_klinik_sistemi.Models.Entities;

public class Pet
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Species { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Breed { get; set; }

    public DateTime? BirthDate { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    public string? Notes { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ApplicationUser Owner { get; set; } = null!;
}
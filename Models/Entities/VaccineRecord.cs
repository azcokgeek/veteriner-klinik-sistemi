using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.Models.Entities;

public class VaccineRecord
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string VaccineName { get; set; } = string.Empty;

    [Required]
    public DateTime ApplicationDate { get; set; }

    public DateTime? NextDoseDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required]
    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;
}
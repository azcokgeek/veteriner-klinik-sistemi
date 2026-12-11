using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.Models.Entities;

public class VeterinaryService
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    [Range(5, 600)]
    public int DurationMinutes { get; set; }

    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}
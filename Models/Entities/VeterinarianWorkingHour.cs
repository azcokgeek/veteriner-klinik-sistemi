using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.Models.Entities;

public class VeterinarianWorkingHour
{
    public int Id { get; set; }

    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeSpan StartTime { get; set; }

    [Required]
    public TimeSpan EndTime { get; set; }

    [Required]
    public int VeterinarianId { get; set; }

    public Veterinarian Veterinarian { get; set; } = null!;
}
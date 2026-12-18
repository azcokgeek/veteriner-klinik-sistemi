using System.ComponentModel.DataAnnotations;
using veteriner_klinik_sistemi.Models.Enums;

namespace veteriner_klinik_sistemi.Models.Entities;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [StringLength(2000)]
    public string? ExaminationNotes { get; set; }

    public AppointmentStatus Status { get; set; }
        = AppointmentStatus.Pending;

    [Required]
    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;

    [Required]
    public int VeterinarianId { get; set; }

    public Veterinarian Veterinarian { get; set; } = null!;

    [Required]
    public int VeterinaryServiceId { get; set; }

    public VeterinaryService VeterinaryService { get; set; } = null!;
}
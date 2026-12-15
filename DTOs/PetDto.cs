using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.DTOs;

public class CreatePetDto
{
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
}

public class PetResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? Notes { get; set; }
    public string OwnerName { get; set; } = string.Empty;
}
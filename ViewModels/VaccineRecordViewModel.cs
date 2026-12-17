using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.ViewModels;

public class VaccineRecordViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Vaccine Name")]
    public string VaccineName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Application Date")]
    [DataType(DataType.Date)]
    public DateTime ApplicationDate { get; set; } = DateTime.Today;

    [Display(Name = "Next Dose Date")]
    [DataType(DataType.Date)]
    public DateTime? NextDoseDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public int PetId { get; set; }
    public string? PetName { get; set; }
}

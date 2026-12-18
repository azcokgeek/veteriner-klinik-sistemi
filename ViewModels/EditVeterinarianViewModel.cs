using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.ViewModels;

public class EditVeterinarianViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Specialization")]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Biography")]
    public string? Biography { get; set; }

    public List<WorkingHourInputViewModel> WorkingHours { get; set; } = new();
}
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace veteriner_klinik_sistemi.ViewModels;

public class CreateAppointmentViewModel
{
    [Required(ErrorMessage = "Please select a pet.")]
    [Display(Name = "Pet")]
    public int PetId { get; set; }

    [Required(ErrorMessage = "Please select a veterinarian.")]
    [Display(Name = "Veterinarian")]
    public int VeterinarianId { get; set; }

    [Required(ErrorMessage = "Please select a service.")]
    [Display(Name = "Service")]
    public int VeterinaryServiceId { get; set; }

    [Required(ErrorMessage = "Please select an appointment date.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Appointment Date")]
    public DateTime AppointmentDate { get; set; }

    [StringLength(500)]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    public IEnumerable<SelectListItem> Pets { get; set; } = [];
    public IEnumerable<SelectListItem> Veterinarians { get; set; } = [];
    public IEnumerable<SelectListItem> Services { get; set; } = [];
}

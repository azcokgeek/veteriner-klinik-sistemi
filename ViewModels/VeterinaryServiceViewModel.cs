using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.ViewModels;

public class VeterinaryServiceViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Service Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "1000000")]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Range(5, 600)]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 30;
}

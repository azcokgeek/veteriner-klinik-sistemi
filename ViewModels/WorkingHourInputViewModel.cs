using System.ComponentModel.DataAnnotations;

namespace veteriner_klinik_sistemi.ViewModels;

public class WorkingHourInputViewModel
{
    public DayOfWeek DayOfWeek { get; set; }

    public bool IsWorkingDay { get; set; }

    [Display(Name = "Start time")]
    public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);

    [Display(Name = "End time")]
    public TimeSpan EndTime { get; set; } = new TimeSpan(17, 0, 0);
}
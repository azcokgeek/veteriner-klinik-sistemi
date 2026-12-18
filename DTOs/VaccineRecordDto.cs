namespace veteriner_klinik_sistemi.DTOs;

public class VaccineRecordDto
{
    public int Id { get; set; }

    public string VaccineName { get; set; } = string.Empty;

    public DateTime ApplicationDate { get; set; }

    public DateTime? NextDoseDate { get; set; }

    public string? Notes { get; set; }
}
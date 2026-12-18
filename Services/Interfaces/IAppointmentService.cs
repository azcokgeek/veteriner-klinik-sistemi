using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Models.Enums;

namespace veteriner_klinik_sistemi.Services.Interfaces;

public interface IAppointmentService
{
    Task<List<Appointment>> GetAllAsync(
        string? memberId = null,
        int? veterinarianId = null);

    Task<Appointment?> GetByIdAsync(int id);

    Task<List<Pet>> GetPetsForMemberAsync(string memberId);

    Task<List<Veterinarian>> GetVeterinariansAsync();

    Task<List<VeterinaryService>> GetServicesAsync();

    Task<bool> IsSlotAvailableAsync(
        int veterinarianId,
        int serviceId,
        DateTime start,
        int? excludedAppointmentId = null);

    Task<(bool Success, string? Error, Appointment? Appointment)> CreateAsync(
        Appointment appointment);

    Task<bool> UpdateStatusAsync(int id, AppointmentStatus status);

    Task<bool> CompleteAppointmentAsync(
        int appointmentId,
        int veterinarianId,
        string examinationNotes);
}
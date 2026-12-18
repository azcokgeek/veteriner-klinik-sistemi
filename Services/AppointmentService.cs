using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Models.Enums;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Services;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync(
        string? memberId = null,
        int? veterinarianId = null)
    {
        var query = _context.Appointments
            .Include(a => a.Pet).ThenInclude(p => p.Owner)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.VeterinaryService)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(memberId))
            query = query.Where(a => a.Pet.OwnerId == memberId);

        if (veterinarianId.HasValue)
            query = query.Where(a => a.VeterinarianId == veterinarianId.Value);

        return await query
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
    }

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.VeterinaryService)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public Task<List<Pet>> GetPetsForMemberAsync(string memberId) =>
        _context.Pets
            .Where(p => p.OwnerId == memberId)
            .OrderBy(p => p.Name)
            .ToListAsync();

    public Task<List<Veterinarian>> GetVeterinariansAsync() =>
        _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.WorkingHours)
            .OrderBy(v => v.User.FullName)
            .ToListAsync();

    public Task<List<VeterinaryService>> GetServicesAsync() =>
        _context.VeterinaryServices
            .OrderBy(s => s.Name)
            .ToListAsync();

    public async Task<bool> IsSlotAvailableAsync(
        int veterinarianId,
        int serviceId,
        DateTime start,
        int? excludedAppointmentId = null)
    {
        var service = await _context.VeterinaryServices
            .FindAsync(serviceId);

        if (service == null || service.DurationMinutes <= 0)
            return false;

        var end = start.AddMinutes(service.DurationMinutes);

        // A service cannot continue into the next calendar day.
        if (end.Date != start.Date)
            return false;

        // Check whether the veterinarian works on this day
        // and whether the entire service fits into working hours.
        var workingHour = await _context.VeterinarianWorkingHours
            .FirstOrDefaultAsync(w =>
                w.VeterinarianId == veterinarianId &&
                w.DayOfWeek == start.DayOfWeek);

        if (workingHour == null)
            return false;

        var startTime = start.TimeOfDay;
        var endTime = end.TimeOfDay;

        if (startTime < workingHour.StartTime ||
            endTime > workingHour.EndTime)
        {
            return false;
        }

        // Check overlapping pending and confirmed appointments.
        var appointments = _context.Appointments.Where(a =>
            a.VeterinarianId == veterinarianId &&
            (a.Status == AppointmentStatus.Pending ||
             a.Status == AppointmentStatus.Confirmed));

        if (excludedAppointmentId.HasValue)
        {
            appointments = appointments.Where(
                a => a.Id != excludedAppointmentId.Value);
        }

        var existingAppointments = await appointments
            .Include(a => a.VeterinaryService)
            .ToListAsync();

        return !existingAppointments.Any(a =>
        {
            var existingEnd = a.AppointmentDate.AddMinutes(
                a.VeterinaryService.DurationMinutes);

            return a.AppointmentDate < end &&
                   existingEnd > start;
        });
    }

    public async Task<(
        bool Success,
        string? Error,
        Appointment? Appointment)> CreateAsync(Appointment appointment)
    {
        if (appointment.AppointmentDate <= DateTime.Now)
        {
            return (
                false,
                "The appointment date must be in the future.",
                null);
        }

        var pet = await _context.Pets.FindAsync(appointment.PetId);

        if (pet == null)
            return (false, "Pet not found.", null);

        if (!await _context.Veterinarians.AnyAsync(
            v => v.Id == appointment.VeterinarianId))
        {
            return (false, "Veterinarian not found.", null);
        }

        if (!await _context.VeterinaryServices.AnyAsync(
            s => s.Id == appointment.VeterinaryServiceId))
        {
            return (false, "Veterinary service not found.", null);
        }

        if (!await IsSlotAvailableAsync(
            appointment.VeterinarianId,
            appointment.VeterinaryServiceId,
            appointment.AppointmentDate))
        {
            return (
                false,
                "The selected veterinarian is not available during this time. Check working hours and existing appointments.",
                null);
        }

        appointment.Status = AppointmentStatus.Pending;

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return (
            true,
            null,
            await GetByIdAsync(appointment.Id));
    }

    public async Task<bool> UpdateStatusAsync(
        int id,
        AppointmentStatus status)
    {
        if (status != AppointmentStatus.Confirmed &&
            status != AppointmentStatus.Cancelled)
        {
            return false;
        }

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null ||
            appointment.Status != AppointmentStatus.Pending)
        {
            return false;
        }

        if (status == AppointmentStatus.Confirmed &&
            !await IsSlotAvailableAsync(
                appointment.VeterinarianId,
                appointment.VeterinaryServiceId,
                appointment.AppointmentDate,
                id))
        {
            return false;
        }

        appointment.Status = status;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CompleteAppointmentAsync(
        int appointmentId,
        int veterinarianId,
        string examinationNotes)
    {
        if (string.IsNullOrWhiteSpace(examinationNotes) ||
            examinationNotes.Length > 2000)
        {
            return false;
        }

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a =>
                a.Id == appointmentId &&
                a.VeterinarianId == veterinarianId);

        if (appointment == null ||
            appointment.Status != AppointmentStatus.Confirmed)
        {
            return false;
        }

        appointment.ExaminationNotes = examinationNotes.Trim();
        appointment.Status = AppointmentStatus.Completed;

        await _context.SaveChangesAsync();

        return true;
    }
}
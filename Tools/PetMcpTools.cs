
using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using veteriner_klinik_sistemi.DTOs;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;
using veteriner_klinik_sistemi.Services;
using veteriner_klinik_sistemi.Models.Enums;

namespace veteriner_klinik_sistemi.Tools;

[McpServerToolType]
public class PetMcpTools
{
    private readonly IPetService _petService;
    private readonly IVaccineRecordService _vaccineRecordService;
    private readonly IAppointmentService _appointmentService;
    
    public PetMcpTools(
    IPetService petService,
    IVaccineRecordService vaccineRecordService,
    IAppointmentService appointmentService)
{
    _petService = petService;
    _vaccineRecordService = vaccineRecordService;
    _appointmentService = appointmentService;
}

    [McpServerTool]
    [Authorize]
    [Description("Lists the logged-in pet owner's pets.")]
    public async Task<List<PetResponseDto>> GetMyPets(
        ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User session not found.");

        var pets = await _petService.GetAllAsync(userId);

        return pets.Select(ToDto).ToList();
    }

    [McpServerTool]
    [Authorize]
    [Description("Gets the details of a pet. Members can only access their own pets. Admins and veterinarians can access all pets.")]
    public async Task<PetResponseDto?> GetPetDetails(
        int petId,
        ClaimsPrincipal user)
    {
        var pet = await _petService.GetByIdAsync(petId);

        if (pet == null)
            return null;

        if (!CanAccessPet(pet, user))
            throw new UnauthorizedAccessException(
                "You are not authorized to view this pet.");

        return ToDto(pet);
    }

    [McpServerTool]
    [Authorize(Roles = "Member")]
    [Description("Registers a new pet for the logged-in member.")]
    public async Task<PetResponseDto> AddPet(
        string name,
        string species,
        string? breed,
        DateTime? birthDate,
        string? gender,
        string? notes,
        ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User session not found.");

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(species))
        {
            throw new ArgumentException(
                "Pet name and species are required.");
        }

        var pet = new Pet
        {
            Name = name,
            Species = species,
            Breed = breed,
            BirthDate = birthDate,
            Gender = gender,
            Notes = notes,
            OwnerId = userId
        };

        await _petService.CreateAsync(pet);

        return ToDto(pet);
    }

    [McpServerTool]
[Authorize(Roles = "Member")]
[Description("Belirtilen tarih ve saatte, seçilen hizmet için uygun veterinerleri listeler. Çakışan randevuları kontrol eder.")]
public async Task<object> GetAvailableVeterinarians(
    int serviceId,
    DateTime appointmentDate,
    ClaimsPrincipal user)
{
    if (appointmentDate <= DateTime.Now)
        throw new ArgumentException("Appointment date must be in the future.");

    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        throw new UnauthorizedAccessException("User session not found.");

    var services = await _appointmentService.GetServicesAsync();
    var selectedService = services.FirstOrDefault(s => s.Id == serviceId);

    if (selectedService == null)
        throw new KeyNotFoundException("Veterinary service not found.");

    var veterinarians = await _appointmentService.GetVeterinariansAsync();

    var availableVeterinarians = new List<object>();

    foreach (var veterinarian in veterinarians)
    {
        var available = await _appointmentService.IsSlotAvailableAsync(
            veterinarian.Id,
            serviceId,
            appointmentDate);

        if (available)
        {
            availableVeterinarians.Add(new
            {
                veterinarian.Id,
                Name = veterinarian.User.FullName,
                veterinarian.Specialization,
                Service = selectedService.Name,
                selectedService.DurationMinutes,
                selectedService.Price,
                AppointmentDate = appointmentDate
            });
        }
    }

    return new
    {
        Service = selectedService.Name,
        AppointmentDate = appointmentDate,
        AvailableVeterinarians = availableVeterinarians
    };
}

    [McpServerTool]
[Authorize(Roles = "Member")]
[Description("Giriş yapan üyenin kendi evcil hayvanı için randevu oluşturur. Veterinerin müsaitliğini ve randevu çakışmalarını kontrol eder. Yeni randevu Pending durumunda oluşturulur.")]
public async Task<object> CreateAppointment(
    int petId,
    int veterinarianId,
    int serviceId,
    DateTime appointmentDate,
    string? notes,
    ClaimsPrincipal user)
{
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
        throw new UnauthorizedAccessException("User session not found.");

    var pets = await _appointmentService.GetPetsForMemberAsync(userId);
    var pet = pets.FirstOrDefault(p => p.Id == petId);

    if (pet == null)
        throw new UnauthorizedAccessException(
            "You cannot create an appointment for this pet.");

    var appointment = new Appointment
    {
        PetId = petId,
        VeterinarianId = veterinarianId,
        VeterinaryServiceId = serviceId,
        AppointmentDate = appointmentDate,
        Notes = notes,
        Status = AppointmentStatus.Pending
    };

    var result = await _appointmentService.CreateAsync(appointment);

    if (!result.Success)
    {
        return new
        {
            Success = false,
            Error = result.Error
        };
    }

    return new
    {
        Success = true,
        Message = "Appointment request created successfully.",
        AppointmentId = result.Appointment!.Id,
        PetName = result.Appointment.Pet.Name,
        VeterinarianName = result.Appointment.Veterinarian.User.FullName,
        ServiceName = result.Appointment.VeterinaryService.Name,
        AppointmentDate = result.Appointment.AppointmentDate,
        Status = result.Appointment.Status.ToString()
    };
}

    [McpServerTool]
    [Authorize]
    [Description("Gets the vaccination history and upcoming vaccine dates of a pet by name. Members can only access their own pets. Admins and veterinarians can access all pets.")]
    public async Task<List<VaccineRecordDto>> GetVaccineSchedule(
        string petName,
        ClaimsPrincipal user)
    {
        if (string.IsNullOrWhiteSpace(petName))
            throw new ArgumentException("Pet name is required.");

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("User session not found.");

        var ownerId = user.IsInRole("Admin")
            || user.IsInRole("Veterinarian")
                ? null
                : userId;

        var pets = await _petService.GetAllAsync(ownerId);

        var pet = pets.FirstOrDefault(p =>
            p.Name.Equals(
                petName.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (pet == null)
            throw new KeyNotFoundException(
                "Pet not found or you are not authorized to access it.");

        var records = await _vaccineRecordService
            .GetByPetIdAsync(pet.Id);

        return records.Select(record => new VaccineRecordDto
        {
            Id = record.Id,
            VaccineName = record.VaccineName,
            ApplicationDate = record.ApplicationDate,
            NextDoseDate = record.NextDoseDate,
            Notes = record.Notes
        }).ToList();
    }

    private static bool CanAccessPet(
        Pet pet,
        ClaimsPrincipal user)
    {
        return user.IsInRole("Admin")
            || user.IsInRole("Veterinarian")
            || (user.IsInRole("Member")
                && pet.OwnerId ==
                user.FindFirstValue(ClaimTypes.NameIdentifier));
    }

    private static PetResponseDto ToDto(Pet pet)
    {
        return new PetResponseDto
        {
            Id = pet.Id,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            BirthDate = pet.BirthDate,
            Gender = pet.Gender,
            Notes = pet.Notes,
            OwnerName = pet.Owner?.FullName ?? string.Empty
        };
    }
}

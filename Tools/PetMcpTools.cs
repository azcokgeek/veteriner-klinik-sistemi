
using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using veteriner_klinik_sistemi.DTOs;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Tools;

[McpServerToolType]
public class PetMcpTools
{
    private readonly IPetService _petService;

    public PetMcpTools(IPetService petService)
    {
        _petService = petService;
    }

    [McpServerTool]
    [Authorize]
    [Description("Giriş yapan hayvan sahibinin kendi evcil hayvanlarını listeler.")]
    public async Task<List<PetResponseDto>> GetMyPets(
        ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            throw new UnauthorizedAccessException("Kullanıcı oturumu bulunamadı.");

        var pets = await _petService.GetAllAsync(userId);

        return pets.Select(ToDto).ToList();
    }

    [McpServerTool]
    [Authorize]
    [Description("Belirtilen evcil hayvanın bilgilerini getirir. Kullanıcı yalnızca kendi hayvanını görebilir; Admin ve Veterinarian tüm hayvanları görebilir.")]
    public async Task<PetResponseDto?> GetPetDetails(
        int petId,
        ClaimsPrincipal user)
    {
        var pet = await _petService.GetByIdAsync(petId);

        if (pet == null)
            return null;

        if (!CanAccessPet(pet, user))
            throw new UnauthorizedAccessException("Bu hayvanı görüntüleme yetkiniz yok.");

        return ToDto(pet);
    }

    [McpServerTool]
    [Authorize(Roles = "Member")]
    [Description("Giriş yapan üyenin hesabına yeni bir evcil hayvan kaydeder.")]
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
            throw new UnauthorizedAccessException("Kullanıcı oturumu bulunamadı.");

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(species))
        {
            throw new ArgumentException("Hayvan adı ve türü zorunludur.");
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

    private static bool CanAccessPet(Pet pet, ClaimsPrincipal user)
    {
        return user.IsInRole("Admin")
            || user.IsInRole("Veterinarian")
            || (user.IsInRole("Member")
                && pet.OwnerId == user.FindFirstValue(ClaimTypes.NameIdentifier));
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

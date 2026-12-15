
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using veteriner_klinik_sistemi.DTOs;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Controllers.Api;

[Route("api/pets")]
[ApiController]
[Authorize]
public class PetsApiController : ControllerBase
{
    private readonly IPetService _petService;

    public PetsApiController(IPetService petService)
    {
        _petService = petService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PetResponseDto>>> GetPets()
    {
        string? ownerId = null;

        if (User.IsInRole("Member"))
        {
            ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        else if (!User.IsInRole("Admin") &&
                 !User.IsInRole("Veterinarian"))
        {
            return Forbid();
        }

        var pets = await _petService.GetAllAsync(ownerId);

        var response = pets.Select(ToDto).ToList();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PetResponseDto>> GetPet(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanAccessPet(pet))
            return Forbid();

        return Ok(ToDto(pet));
    }

    [HttpPost]
    [Authorize(Roles = "Member")]
    public async Task<ActionResult<PetResponseDto>> CreatePet(
        CreatePetDto dto)
    {
        var pet = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
            Notes = dto.Notes,
            OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        };

        await _petService.CreateAsync(pet);

        var response = ToDto(pet);

        return CreatedAtAction(
            nameof(GetPet),
            new { id = pet.Id },
            response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePet(
        int id,
        CreatePetDto dto)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        var updatedPet = new Pet
        {
            Name = dto.Name,
            Species = dto.Species,
            Breed = dto.Breed,
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
            Notes = dto.Notes
        };

        await _petService.UpdateAsync(id, updatedPet);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePet(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        await _petService.DeleteAsync(id);

        return NoContent();
    }

    private bool CanAccessPet(Pet pet)
    {
        return User.IsInRole("Admin")
            || User.IsInRole("Veterinarian")
            || (User.IsInRole("Member")
                && pet.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));
    }

    private bool CanManagePet(Pet pet)
    {
        return User.IsInRole("Admin")
            || (User.IsInRole("Member")
                && pet.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));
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

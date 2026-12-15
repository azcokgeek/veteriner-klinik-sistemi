
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize]
public class PetController : Controller
{
    private readonly IPetService _petService;

    public PetController(IPetService petService)
    {
        _petService = petService;
    }

    public async Task<IActionResult> Index()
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

        return View(pets);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!User.IsInRole("Member") && !User.IsInRole("Admin"))
            return Forbid();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pet pet)
    {
        if (!User.IsInRole("Member") && !User.IsInRole("Admin"))
            return Forbid();

        pet.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        pet.Owner = null!;

        ModelState.Remove(nameof(Pet.OwnerId));
        ModelState.Remove(nameof(Pet.Owner));

        if (!ModelState.IsValid)
            return View(pet);

        await _petService.CreateAsync(pet);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanAccessPet(pet))
            return Forbid();

        return View(pet);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pet updatedPet)
    {
        if (id != updatedPet.Id)
            return BadRequest();

        var existingPet = await _petService.GetByIdAsync(id);

        if (existingPet == null)
            return NotFound();

        if (!CanManagePet(existingPet))
            return Forbid();

        ModelState.Remove(nameof(Pet.Owner));
        ModelState.Remove(nameof(Pet.OwnerId));

        if (!ModelState.IsValid)
            return View(updatedPet);

        await _petService.UpdateAsync(id, updatedPet);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        return View(pet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _petService.GetByIdAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        await _petService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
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
}

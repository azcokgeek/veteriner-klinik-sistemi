using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize]
public class PetController : Controller
{
    private readonly ApplicationDbContext _context;

    public PetController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Üyeler yalnızca kendi hayvanlarını görür.
    // Veteriner ve Admin tüm hayvanları görebilir.
    public async Task<IActionResult> Index()
    {
        var petsQuery = _context.Pets
            .Include(p => p.Owner)
            .AsQueryable();

        if (User.IsInRole("Member"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            petsQuery = petsQuery.Where(p => p.OwnerId == userId);
        }

        var pets = await petsQuery.ToListAsync();

        return View(pets);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pet pet)
    {
        // Sahiplik bilgisi kullanıcıdan değil, oturumdan alınır.
        pet.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        pet.Owner = null!;

        ModelState.Remove(nameof(Pet.OwnerId));
        ModelState.Remove(nameof(Pet.Owner));

        if (!ModelState.IsValid)
        {
            return View(pet);
        }

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var pet = await _context.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet == null)
            return NotFound();

        if (!CanAccessPet(pet))
            return Forbid();

        return View(pet);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _context.Pets.FindAsync(id);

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

        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        ModelState.Remove(nameof(Pet.Owner));
        ModelState.Remove(nameof(Pet.OwnerId));

        if (!ModelState.IsValid)
            return View(updatedPet);

        pet.Name = updatedPet.Name;
        pet.Species = updatedPet.Species;
        pet.Breed = updatedPet.Breed;
        pet.BirthDate = updatedPet.BirthDate;
        pet.Gender = updatedPet.Gender;
        pet.Notes = updatedPet.Notes;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _context.Pets
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);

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
        var pet = await _context.Pets.FindAsync(id);

        if (pet == null)
            return NotFound();

        if (!CanManagePet(pet))
            return Forbid();

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool CanAccessPet(Pet pet)
    {
        return User.IsInRole("Admin")
            || User.IsInRole("Veterinarian")
            || pet.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    private bool CanManagePet(Pet pet)
    {
        return User.IsInRole("Admin")
            || (User.IsInRole("Member")
                && pet.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}
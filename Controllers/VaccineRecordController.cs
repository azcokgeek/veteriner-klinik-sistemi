using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Services.Interfaces;
using veteriner_klinik_sistemi.ViewModels;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize]
public class VaccineRecordController : Controller
{
    private readonly IVaccineRecordService _vaccineRecordService;
    private readonly IPetService _petService;

    public VaccineRecordController(
        IVaccineRecordService vaccineRecordService,
        IPetService petService)
    {
        _vaccineRecordService = vaccineRecordService;
        _petService = petService;
    }

    public async Task<IActionResult> Index(int petId)
    {
        var pet = await _petService.GetByIdAsync(petId);
        if (pet == null) return NotFound();
        if (!CanAccessPet(pet)) return Forbid();

        ViewBag.Pet = pet;
        var records = await _vaccineRecordService.GetByPetIdAsync(petId);
        return View(records);
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpGet]
    public async Task<IActionResult> Create(int petId)
    {
        var pet = await _petService.GetByIdAsync(petId);
        if (pet == null) return NotFound();

        return View(new VaccineRecordViewModel
        {
            PetId = pet.Id,
            PetName = pet.Name,
            ApplicationDate = DateTime.Today
        });
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VaccineRecordViewModel model)
    {
        var pet = await _petService.GetByIdAsync(model.PetId);
        if (pet == null) return NotFound();

        if (model.NextDoseDate.HasValue && model.NextDoseDate.Value.Date < model.ApplicationDate.Date)
            ModelState.AddModelError(nameof(model.NextDoseDate), "The next dose date cannot be earlier than the application date.");

        if (!ModelState.IsValid)
        {
            model.PetName = pet.Name;
            return View(model);
        }

        await _vaccineRecordService.CreateAsync(new VaccineRecord
        {
            VaccineName = model.VaccineName,
            ApplicationDate = model.ApplicationDate,
            NextDoseDate = model.NextDoseDate,
            Notes = model.Notes,
            PetId = pet.Id
        });

        return RedirectToAction(nameof(Index), new { petId = pet.Id });
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var record = await _vaccineRecordService.GetByIdAsync(id);
        if (record == null) return NotFound();

        return View(new VaccineRecordViewModel
        {
            Id = record.Id,
            VaccineName = record.VaccineName,
            ApplicationDate = record.ApplicationDate,
            NextDoseDate = record.NextDoseDate,
            Notes = record.Notes,
            PetId = record.PetId,
            PetName = record.Pet.Name
        });
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VaccineRecordViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var record = await _vaccineRecordService.GetByIdAsync(id);
        if (record == null) return NotFound();

        if (model.NextDoseDate.HasValue && model.NextDoseDate.Value.Date < model.ApplicationDate.Date)
            ModelState.AddModelError(nameof(model.NextDoseDate), "The next dose date cannot be earlier than the application date.");

        if (!ModelState.IsValid)
        {
            model.PetId = record.PetId;
            model.PetName = record.Pet.Name;
            return View(model);
        }

        await _vaccineRecordService.UpdateAsync(id, new VaccineRecord
        {
            VaccineName = model.VaccineName,
            ApplicationDate = model.ApplicationDate,
            NextDoseDate = model.NextDoseDate,
            Notes = model.Notes
        });

        return RedirectToAction(nameof(Index), new { petId = record.PetId });
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _vaccineRecordService.GetByIdAsync(id);
        if (record == null) return NotFound();

        var petId = record.PetId;
        await _vaccineRecordService.DeleteAsync(id);
        return RedirectToAction(nameof(Index), new { petId });
    }

    private bool CanAccessPet(Pet pet)
    {
        return User.IsInRole("Admin")
            || User.IsInRole("Veterinarian")
            || (User.IsInRole("Member") &&
                pet.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier));
    }
}

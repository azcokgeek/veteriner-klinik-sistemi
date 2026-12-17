using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.ViewModels;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinaryServiceController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinaryServiceController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.VeterinaryServices.OrderBy(s => s.Name).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new VeterinaryServiceViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinaryServiceViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.VeterinaryServices.Add(new VeterinaryService
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            Price = model.Price,
            DurationMinutes = model.DurationMinutes
        });
        await _context.SaveChangesAsync();
        TempData["Success"] = "The service has been created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _context.VeterinaryServices.FindAsync(id);
        if (service == null) return NotFound();
        return View(new VeterinaryServiceViewModel
        {
            Id = service.Id, Name = service.Name, Description = service.Description,
            Price = service.Price, DurationMinutes = service.DurationMinutes
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VeterinaryServiceViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var service = await _context.VeterinaryServices.FindAsync(model.Id);
        if (service == null) return NotFound();

        service.Name = model.Name.Trim();
        service.Description = model.Description?.Trim();
        service.Price = model.Price;
        service.DurationMinutes = model.DurationMinutes;
        await _context.SaveChangesAsync();
        TempData["Success"] = "The service has been updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _context.VeterinaryServices.FindAsync(id);
        if (service == null) return NotFound();

        if (await _context.Appointments.AnyAsync(a => a.VeterinaryServiceId == id))
        {
            TempData["Error"] = "This service cannot be deleted because appointments are associated with it.";
            return RedirectToAction(nameof(Index));
        }

        _context.VeterinaryServices.Remove(service);
        await _context.SaveChangesAsync();
        TempData["Success"] = "The service has been deleted.";
        return RedirectToAction(nameof(Index));
    }
}

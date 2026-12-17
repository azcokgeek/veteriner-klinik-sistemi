using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Data;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Models.Identity;
using veteriner_klinik_sistemi.ViewModels;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinarianController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinarianController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var veterinarians = await _context.Veterinarians
            .Include(v => v.User)
            .OrderBy(v => v.User.FullName)
            .ToListAsync();
        return View(veterinarians);
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateVeterinarianViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVeterinarianViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        if (await _userManager.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already registered.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            FullName = model.FullName.Trim(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Veterinarian");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            foreach (var error in roleResult.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        _context.Veterinarians.Add(new Veterinarian
        {
            UserId = user.Id,
            Specialization = model.Specialization.Trim(),
            Biography = model.Biography?.Trim()
        });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "The veterinarian profile could not be created.");
            return View(model);
        }

        TempData["Success"] = "The veterinarian account and profile have been created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var veterinarian = await _context.Veterinarians.Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veterinarian == null) return NotFound();

        return View(new EditVeterinarianViewModel
        {
            Id = veterinarian.Id,
            FullName = veterinarian.User.FullName,
            Email = veterinarian.User.Email ?? string.Empty,
            Specialization = veterinarian.Specialization,
            Biography = veterinarian.Biography
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditVeterinarianViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var veterinarian = await _context.Veterinarians.Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == model.Id);
        if (veterinarian == null) return NotFound();

        var email = model.Email.Trim();
        var otherUser = await _userManager.FindByEmailAsync(email);
        if (otherUser != null && otherUser.Id != veterinarian.UserId)
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already used by another account.");
            return View(model);
        }

        veterinarian.User.FullName = model.FullName.Trim();
        veterinarian.User.Email = email;
        veterinarian.User.UserName = email;
        veterinarian.Specialization = model.Specialization.Trim();
        veterinarian.Biography = model.Biography?.Trim();

        var updateResult = await _userManager.UpdateAsync(veterinarian.User);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = "Veterinarian details have been updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veterinarian == null) return NotFound();

        if (await _context.Appointments.AnyAsync(a => a.VeterinarianId == id))
        {
            TempData["Error"] = "This veterinarian cannot be deleted because appointments are associated with this profile.";
            return RedirectToAction(nameof(Index));
        }

        _context.Veterinarians.Remove(veterinarian);
        await _context.SaveChangesAsync();

        await _userManager.RemoveFromRoleAsync(veterinarian.User, "Veterinarian");
        TempData["Success"] = "The veterinarian profile has been deleted. The user account was kept.";
        return RedirectToAction(nameof(Index));
    }
}

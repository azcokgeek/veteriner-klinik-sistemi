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

    public VeterinarianController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var veterinarians = await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.WorkingHours)
            .OrderBy(v => v.User.FullName)
            .ToListAsync();

        return View(veterinarians);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateVeterinarianViewModel
        {
            WorkingHours = CreateDefaultWorkingHourInputs()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateVeterinarianViewModel model)
    {
        ValidateWorkingHours(model.WorkingHours);

        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "This email address is already registered.");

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
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Veterinarian");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        var veterinarian = new Veterinarian
        {
            UserId = user.Id,
            Specialization = model.Specialization.Trim(),
            Biography = model.Biography?.Trim(),
            WorkingHours = BuildWorkingHours(model.WorkingHours)
        };

        _context.Veterinarians.Add(veterinarian);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            await _userManager.DeleteAsync(user);

            ModelState.AddModelError(
                string.Empty,
                "The veterinarian profile could not be created.");

            return View(model);
        }

        TempData["Success"] =
            "The veterinarian account, profile, and working hours have been created.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.WorkingHours)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
            return NotFound();

        return View(new EditVeterinarianViewModel
        {
            Id = veterinarian.Id,
            FullName = veterinarian.User.FullName,
            Email = veterinarian.User.Email ?? string.Empty,
            Specialization = veterinarian.Specialization,
            Biography = veterinarian.Biography,
            WorkingHours = BuildWorkingHourInputs(veterinarian.WorkingHours)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditVeterinarianViewModel model)
    {
        ValidateWorkingHours(model.WorkingHours);

        if (!ModelState.IsValid)
            return View(model);

        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.WorkingHours)
            .FirstOrDefaultAsync(v => v.Id == model.Id);

        if (veterinarian == null)
            return NotFound();

        var email = model.Email.Trim();
        var otherUser = await _userManager.FindByEmailAsync(email);

        if (otherUser != null && otherUser.Id != veterinarian.UserId)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "This email address is already used by another account.");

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
            foreach (var error in updateResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        _context.VeterinarianWorkingHours.RemoveRange(veterinarian.WorkingHours);

        veterinarian.WorkingHours = BuildWorkingHours(model.WorkingHours);

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Veterinarian details and working hours have been updated.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
            return NotFound();

        if (await _context.Appointments.AnyAsync(a => a.VeterinarianId == id))
        {
            TempData["Error"] =
                "This veterinarian cannot be deleted because appointments are associated with this profile.";

            return RedirectToAction(nameof(Index));
        }

        _context.Veterinarians.Remove(veterinarian);
        await _context.SaveChangesAsync();

        await _userManager.RemoveFromRoleAsync(
            veterinarian.User,
            "Veterinarian");

        TempData["Success"] =
            "The veterinarian profile has been deleted. The user account was kept.";

        return RedirectToAction(nameof(Index));
    }

    private static List<WorkingHourInputViewModel>
        CreateDefaultWorkingHourInputs()
    {
        return Enum.GetValues<DayOfWeek>()
            .OrderBy(day => day == DayOfWeek.Sunday ? 7 : (int)day)
            .Select(day => new WorkingHourInputViewModel
            {
                DayOfWeek = day,
                IsWorkingDay = false,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            })
            .ToList();
    }

    private static List<WorkingHourInputViewModel>
        BuildWorkingHourInputs(
            ICollection<VeterinarianWorkingHour> workingHours)
    {
        return Enum.GetValues<DayOfWeek>()
            .OrderBy(day => day == DayOfWeek.Sunday ? 7 : (int)day)
            .Select(day =>
            {
                var existing = workingHours
                    .FirstOrDefault(w => w.DayOfWeek == day);

                return new WorkingHourInputViewModel
                {
                    DayOfWeek = day,
                    IsWorkingDay = existing != null,
                    StartTime = existing?.StartTime
                        ?? new TimeSpan(9, 0, 0),
                    EndTime = existing?.EndTime
                        ?? new TimeSpan(17, 0, 0)
                };
            })
            .ToList();
    }

    private static List<VeterinarianWorkingHour> BuildWorkingHours(
        IEnumerable<WorkingHourInputViewModel> inputs)
    {
        return inputs
            .Where(w => w.IsWorkingDay)
            .Select(w => new VeterinarianWorkingHour
            {
                DayOfWeek = w.DayOfWeek,
                StartTime = w.StartTime,
                EndTime = w.EndTime
            })
            .ToList();
    }

    private void ValidateWorkingHours(
        IEnumerable<WorkingHourInputViewModel> workingHours)
    {
        var selectedDays = workingHours
            .Where(w => w.IsWorkingDay)
            .ToList();

        if (!selectedDays.Any())
        {
            ModelState.AddModelError(
                nameof(CreateVeterinarianViewModel.WorkingHours),
                "At least one working day must be selected.");

            return;
        }

        if (selectedDays.Any(w =>
            w.StartTime < TimeSpan.Zero ||
            w.EndTime > TimeSpan.FromHours(24) ||
            w.StartTime >= w.EndTime))
        {
            ModelState.AddModelError(
                nameof(CreateVeterinarianViewModel.WorkingHours),
                "Working hours must have a valid start and end time. End time must be later than start time.");
        }

        if (selectedDays.Select(w => w.DayOfWeek).Distinct().Count()
            != selectedDays.Count)
        {
            ModelState.AddModelError(
                nameof(CreateVeterinarianViewModel.WorkingHours),
                "A weekday cannot be selected more than once.");
        }
    }
}
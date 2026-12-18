using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Models.Enums;
using veteriner_klinik_sistemi.Services.Interfaces;
using veteriner_klinik_sistemi.ViewModels;

namespace veteriner_klinik_sistemi.Controllers;

[Authorize]
public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole("Member"))
        {
            var memberId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            return View(await _appointmentService.GetAllAsync(
                memberId: memberId));
        }

        if (User.IsInRole("Admin"))
        {
            return View(await _appointmentService.GetAllAsync());
        }

        if (User.IsInRole("Veterinarian"))
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            var veterinarians =
                await _appointmentService.GetVeterinariansAsync();

            var veterinarian = veterinarians
                .FirstOrDefault(v => v.UserId == userId);

            if (veterinarian == null)
                return View(new List<Appointment>());

            return View(await _appointmentService.GetAllAsync(
                veterinarianId: veterinarian.Id));
        }

        return Forbid();
    }

    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateAppointmentViewModel
        {
            AppointmentDate = DateTime.Now.AddDays(1)
                .Date.AddHours(9)
        };

        await PopulateSelectLists(model);

        if (!model.Pets.Any() ||
            !model.Veterinarians.Any() ||
            !model.Services.Any())
        {
            TempData["Error"] =
                "Pets, veterinarians, and services must be available before booking an appointment.";
        }

        return View(model);
    }

    [Authorize(Roles = "Member")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAppointmentViewModel model)
    {
        var memberId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var pet = (await _appointmentService.GetPetsForMemberAsync(
            memberId))
            .FirstOrDefault(p => p.Id == model.PetId);

        if (pet == null)
        {
            ModelState.AddModelError(
                nameof(model.PetId),
                "You can only book appointments for your own pets.");
        }

        if (model.AppointmentDate <= DateTime.Now)
        {
            ModelState.AddModelError(
                nameof(model.AppointmentDate),
                "The appointment date must be in the future.");
        }

        if (ModelState.IsValid)
        {
            var appointment = new Appointment
            {
                PetId = model.PetId,
                VeterinarianId = model.VeterinarianId,
                VeterinaryServiceId = model.VeterinaryServiceId,
                AppointmentDate = model.AppointmentDate,
                Notes = model.Notes,
                Status = AppointmentStatus.Pending
            };

            var result = await _appointmentService.CreateAsync(
                appointment);

            if (result.Success)
            {
                TempData["Success"] =
                    "Your appointment request has been submitted and is pending approval.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "The appointment could not be created.");
        }

        await PopulateSelectLists(model);

        return View(model);
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        if (!await CanManageAppointment(id))
            return Forbid();

        if (!await _appointmentService.UpdateStatusAsync(
            id,
            AppointmentStatus.Confirmed))
        {
            TempData["Error"] =
                "The appointment could not be confirmed. Check its status, working hours, and time availability.";
        }
        else
        {
            TempData["Success"] =
                "The appointment has been confirmed.";
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        if (!await CanManageAppointment(id))
            return Forbid();

        if (!await _appointmentService.UpdateStatusAsync(
            id,
            AppointmentStatus.Cancelled))
        {
            TempData["Error"] =
                "The appointment could not be rejected. Only pending appointments can be rejected.";
        }
        else
        {
            TempData["Success"] =
                "The appointment has been rejected.";
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(
        int id,
        string examinationNotes)
    {
        if (string.IsNullOrWhiteSpace(examinationNotes))
        {
            TempData["Error"] =
                "Examination notes cannot be empty.";

            return RedirectToAction(nameof(Index));
        }

        if (examinationNotes.Length > 2000)
        {
            TempData["Error"] =
                "Examination notes cannot exceed 2000 characters.";

            return RedirectToAction(nameof(Index));
        }

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var veterinarian = (await _appointmentService
            .GetVeterinariansAsync())
            .FirstOrDefault(v => v.UserId == userId);

        if (veterinarian == null)
            return Forbid();

        var success = await _appointmentService
            .CompleteAppointmentAsync(
                id,
                veterinarian.Id,
                examinationNotes);

        if (!success)
        {
            TempData["Error"] =
                "The appointment could not be completed. Check its assignment and status.";
        }
        else
        {
            TempData["Success"] =
                "Examination notes saved and appointment completed.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CanManageAppointment(int id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
            return false;

        if (User.IsInRole("Admin"))
            return true;

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return User.IsInRole("Veterinarian") &&
               appointment.Veterinarian.UserId == userId;
    }

    private async Task PopulateSelectLists(
        CreateAppointmentViewModel model)
    {
        var memberId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        model.Pets = (await _appointmentService
            .GetPetsForMemberAsync(memberId))
            .Select(p => new SelectListItem(
                $"{p.Name} ({p.Species})",
                p.Id.ToString()))
            .ToList();

        model.Veterinarians = (await _appointmentService
            .GetVeterinariansAsync())
            .Select(v => new SelectListItem(
                $"{v.User.FullName} - {v.Specialization}",
                v.Id.ToString()))
            .ToList();

        model.Services = (await _appointmentService
            .GetServicesAsync())
            .Select(s => new SelectListItem(
                $"{s.Name} ({s.DurationMinutes} dk - {s.Price:C})",
                s.Id.ToString()))
            .ToList();
    }
}
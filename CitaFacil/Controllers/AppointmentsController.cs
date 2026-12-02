using CitaFacil.Data;
using CitaFacil.Models;
using CitaFacil.Services;
using CitaFacil.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Controllers;

public class AppointmentsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IAppointmentService _appointments;

    public AppointmentsController(AppDbContext context, IAppointmentService appointments)
    {
        _context = context;
        _appointments = appointments;
    }

    // GET: /Appointments?status=Pending
    public async Task<IActionResult> Index(AppointmentStatus? status)
    {
        var query = _context.Appointments
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        var appointments = await query
            .OrderByDescending(a => a.StartTime)
            .ToListAsync();

        ViewData["SelectedStatus"] = status;
        return View(appointments);
    }

    // GET: /Appointments/Create
    public async Task<IActionResult> Create()
    {
        var model = new AppointmentFormViewModel();
        await FillOptionsAsync(model);

        return View(model);
    }

    // POST: /Appointments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _appointments.CreateAsync(
                model.CustomerId!.Value,
                model.ServiceId!.Value,
                model.StartTime!.Value,
                model.Notes);

            if (result.Succeeded)
            {
                TempData["Success"] = "Cita agendada correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Error!);
        }

        await FillOptionsAsync(model);
        return View(model);
    }

    // GET: /Appointments/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        var model = new AppointmentFormViewModel
        {
            Id = appointment.Id,
            CustomerId = appointment.CustomerId,
            ServiceId = appointment.ServiceId,
            StartTime = appointment.StartTime,
            Notes = appointment.Notes
        };

        await FillOptionsAsync(model);
        return View(model);
    }

    // POST: /Appointments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AppointmentFormViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var result = await _appointments.UpdateAsync(
                id,
                model.CustomerId!.Value,
                model.ServiceId!.Value,
                model.StartTime!.Value,
                model.Notes);

            if (result.Succeeded)
            {
                TempData["Success"] = "Cita actualizada.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, result.Error!);
        }

        await FillOptionsAsync(model);
        return View(model);
    }

    // POST: /Appointments/ChangeStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, AppointmentStatus status)
    {
        var result = await _appointments.ChangeStatusAsync(id, status);

        if (result.Succeeded)
        {
            TempData["Success"] = "Estado actualizado.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    // Llena los desplegables del formulario
    private async Task FillOptionsAsync(AppointmentFormViewModel model)
    {
        model.CustomerOptions = await _context.Customers
            .OrderBy(c => c.FullName)
            .Select(c => new SelectListItem(c.FullName, c.Id.ToString()))
            .ToListAsync();

        model.ServiceOptions = await _context.Services
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem(
                $"{s.Name} ({s.DurationMinutes} min)", s.Id.ToString()))
            .ToListAsync();
    }
}
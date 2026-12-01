using CitaFacil.Data;
using CitaFacil.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Controllers;

public class ServicesController : Controller
{
    private readonly AppDbContext _context;
    public ServicesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Services
    public async Task<IActionResult> Index()
    {
        var services = await _context.Services
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(services);
    }

    // GET: /Services/Create
    public IActionResult Create()
    {
        return View(new Service());
    }

    // POST: /Services/Create
    // [Bind] limita que campos se aceptan del formulario 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,Description,DurationMinutes,Price,IsActive")] Service service)
    {
        if (!ModelState.IsValid)
        {
            return View(service);
        }

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Servicio creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Services/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            return NotFound();
        }

        return View(service);
    }

    // POST: /Services/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Name,Description,DurationMinutes,Price,IsActive")] Service service)
    {
        if (id != service.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(service);
        }

        _context.Services.Update(service);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Servicio actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Services/ToggleActive/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            return NotFound();
        }

        service.IsActive = !service.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // POST: /Services/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
        {
            return NotFound();
        }

        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.ServiceId == id);

        if (hasAppointments)
        {
            TempData["Error"] = "Este servicio tiene citas registradas. Desactívalo en lugar de borrarlo.";
            return RedirectToAction(nameof(Index));
        }

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Servicio eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
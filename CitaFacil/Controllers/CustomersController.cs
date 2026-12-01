using CitaFacil.Data;
using CitaFacil.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Controllers;

public class CustomersController : Controller
{
    private readonly AppDbContext _context;

    public CustomersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Customers
    public async Task<IActionResult> Index()
    {
        var customers = await _context.Customers
            .OrderBy(c => c.FullName)
            .ToListAsync();

        return View(customers);
    }

    // GET: /Customers/Details/5
    // Muestra los datos del cliente y su historial de citas
    public async Task<IActionResult> Details(int id)
    {
        // Include trae las citas junto al cliente y ThenInclude el servicio de cada cita
        var customer = await _context.Customers
            .Include(c => c.Appointments)
                .ThenInclude(a => a.Service)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // GET: /Customers/Create
    public IActionResult Create()
    {
        return View(new Customer());
    }

    // POST: /Customers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("FullName,Email,Phone")] Customer customer)
    {
        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Cliente registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Customers/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: /Customers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,FullName,Email,Phone")] Customer customer)
    {
        if (id != customer.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Cliente actualizado.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Customers/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound();
        }

        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.CustomerId == id);

        if (hasAppointments)
        {
            TempData["Error"] = "Este cliente tiene citas registradas y no se puede eliminar.";
            return RedirectToAction(nameof(Index));
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Cliente eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
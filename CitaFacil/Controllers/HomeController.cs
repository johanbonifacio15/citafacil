using System.Diagnostics;
using CitaFacil.Data;
using CitaFacil.Models;
using CitaFacil.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitaFacil.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var today = now.Date;

        var model = new DashboardViewModel
        {
            TotalAppointments = await _context.Appointments.CountAsync(),

            PendingAppointments = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Pending),

            CompletedAppointments = await _context.Appointments
                .CountAsync(a => a.Status == AppointmentStatus.Completed),

            TodayAppointments = await _context.Appointments
                .CountAsync(a => a.StartTime >= today
                              && a.StartTime < today.AddDays(1)
                              && a.Status != AppointmentStatus.Cancelled),

            UpcomingAppointments = await _context.Appointments
                .Include(a => a.Customer)
                .Include(a => a.Service)
                .Where(a => a.StartTime >= now
                         && (a.Status == AppointmentStatus.Pending
                          || a.Status == AppointmentStatus.Confirmed))
                .OrderBy(a => a.StartTime)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
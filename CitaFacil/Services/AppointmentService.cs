using CitaFacil.Data;
using CitaFacil.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime;

namespace CitaFacil.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;
    private readonly IBusinessSettingsService _settings;


    public AppointmentService(AppDbContext context, IBusinessSettingsService settings)
    {
        _context = context;
        _settings = settings;
    }

    public async Task<ServiceResult> CreateAsync(
        int customerId, int serviceId, DateTime startTime, string? notes)
    {
        var (result, service) = await ValidateAsync(
            customerId, serviceId, startTime, checkPast: true);

        if (!result.Succeeded)
        {
            return result;
        }

        var appointment = new Appointment
        {
            CustomerId = customerId,
            ServiceId = serviceId,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(service!.DurationMinutes),
            Notes = notes,
            Status = AppointmentStatus.Pending
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(
        int id, int customerId, int serviceId, DateTime startTime, string? notes)
    {
        var appointment = await _context.Appointments.FindAsync(id);

        if (appointment == null)
        {
            return ServiceResult.Fail("La cita no existe.");
        }

        if (appointment.Status is AppointmentStatus.Cancelled or AppointmentStatus.Completed)
        {
            return ServiceResult.Fail("Solo se pueden editar citas pendientes o confirmadas.");
        }

        // La regla de "no en el pasado" solo aplica si se cambió la hora
        var (result, service) = await ValidateAsync(
            customerId, serviceId, startTime,
            checkPast: appointment.StartTime != startTime,
            ignoreAppointmentId: id);

        if (!result.Succeeded)
        {
            return result;
        }

        appointment.CustomerId = customerId;
        appointment.ServiceId = serviceId;
        appointment.StartTime = startTime;
        appointment.EndTime = startTime.AddMinutes(service!.DurationMinutes);
        appointment.Notes = notes;

        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ChangeStatusAsync(int id, AppointmentStatus status)
    {
        var appointment = await _context.Appointments.FindAsync(id);

        if (appointment == null)
        {
            return ServiceResult.Fail("La cita no existe.");
        }

        // Reactivar una cita cancelada podría cruzarla con otra, así que no se permite
        if (appointment.Status == AppointmentStatus.Cancelled)
        {
            return ServiceResult.Fail("Una cita cancelada no se puede reactivar.");
        }

        appointment.Status = status;
        await _context.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    // Reglas compartidas por crear y editar. Devuelve el servicio para
    // poder calcular la hora de fin.
    private async Task<(ServiceResult Result, Service? Service)> ValidateAsync(
        int customerId,
        int serviceId,
        DateTime start,
        bool checkPast,
        int ignoreAppointmentId = 0)
    {
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == customerId);

        if (!customerExists)
        {
            return (ServiceResult.Fail("El cliente seleccionado no existe."), null);
        }

        var service = await _context.Services.FindAsync(serviceId);

        if (service == null || !service.IsActive)
        {
            return (ServiceResult.Fail("El servicio seleccionado no está disponible."), null);
        }

        if (checkPast && start < DateTime.Now)
        {
            return (ServiceResult.Fail("No se puede agendar una cita en el pasado."), null);
        }

        var end = start.AddMinutes(service.DurationMinutes);

        // La cita debe empezar y terminar dentro del horario especificado
        var settings = await _settings.GetAsync();
        var opens = start.Date + settings.OpenTime.ToTimeSpan();
        var closes = start.Date + settings.CloseTime.ToTimeSpan();

        if (start < opens || end > closes)
        {
            return (ServiceResult.Fail(
                $"El horario de atención es de {opens:HH:mm} a {closes:HH:mm}."), null);
        }

        var conflict = await _context.Appointments
            .Where(a => a.Id != ignoreAppointmentId
                     && a.Status != AppointmentStatus.Cancelled
                     && a.StartTime < end
                     && a.EndTime > start)
            .OrderBy(a => a.StartTime)
            .FirstOrDefaultAsync();

        if (conflict != null)
        {
            return (ServiceResult.Fail(
                $"Ese horario se cruza con otra cita ({conflict.StartTime:HH:mm} a {conflict.EndTime:HH:mm})."), null);
        }

        return (ServiceResult.Ok(), service);
    }
}
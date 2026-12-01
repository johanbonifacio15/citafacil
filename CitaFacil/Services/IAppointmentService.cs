using CitaFacil.Models;

namespace CitaFacil.Services;

public interface IAppointmentService
{
    Task<ServiceResult> CreateAsync(
        int customerId, int serviceId, DateTime startTime, string? notes);

    Task<ServiceResult> UpdateAsync(
        int id, int customerId, int serviceId, DateTime startTime, string? notes);

    Task<ServiceResult> ChangeStatusAsync(int id, AppointmentStatus status);
}
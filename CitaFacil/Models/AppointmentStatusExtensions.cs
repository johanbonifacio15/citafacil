namespace CitaFacil.Models;

// Metodo de extension
public static class AppointmentStatusExtensions
{
    public static string ToLabel(this AppointmentStatus status) => status switch
    {
        AppointmentStatus.Pending => "Pendiente",
        AppointmentStatus.Confirmed => "Confirmada",
        AppointmentStatus.Completed => "Completada",
        AppointmentStatus.Cancelled => "Cancelada",
        _ => status.ToString()
    };

    public static string ToBadgeClass(this AppointmentStatus status) => status switch
    {
        AppointmentStatus.Pending => "text-bg-warning",
        AppointmentStatus.Confirmed => "text-bg-primary",
        AppointmentStatus.Completed => "text-bg-success",
        AppointmentStatus.Cancelled => "text-bg-secondary",
        _ => "text-bg-light"
    };
}
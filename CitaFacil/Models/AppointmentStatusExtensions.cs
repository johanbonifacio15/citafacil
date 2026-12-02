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
        AppointmentStatus.Pending => "badge-soft-amber",
        AppointmentStatus.Confirmed => "badge-soft-blue",
        AppointmentStatus.Completed => "badge-soft-green",
        AppointmentStatus.Cancelled => "badge-soft-gray",
        _ => "badge-soft-gray"
    };
}
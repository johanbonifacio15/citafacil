using CitaFacil.Models;

namespace CitaFacil.ViewModels;

public class DashboardViewModel
{
    public int TotalAppointments { get; set; }
    public int TodayAppointments { get; set; }
    public int PendingAppointments { get; set; }
    public int CompletedAppointments { get; set; }

    public List<Appointment> UpcomingAppointments { get; set; } = new();
}
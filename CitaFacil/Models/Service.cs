using System.ComponentModel.DataAnnotations;

namespace CitaFacil.Models;

public class Service
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    // Para calcular la duracion de una cita en minutos
    [Range(5, 480)]
    public int DurationMinutes { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    // Si un servicio no esta activo no se puede elegir
    public bool IsActive { get; set; } = true;

    public List<Appointment> Appointments { get; set; } = new();
}
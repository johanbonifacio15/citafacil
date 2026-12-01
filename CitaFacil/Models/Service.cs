using System.ComponentModel.DataAnnotations;

namespace CitaFacil.Models;

public class Service
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres")]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    // Para calcular la duracion de una cita en minutos
    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos")]
    [Display(Name = "Duración (minutos)")]
    public int DurationMinutes { get; set; }

    [Range(0, 100000, ErrorMessage = "El precio debe estar entre 0 y 100,000")]
    [Display(Name = "Precio")]
    public decimal Price { get; set; }

    // Si un servicio no esta activo no se puede elegir
    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;

    public List<Appointment> Appointments { get; set; } = new();
}
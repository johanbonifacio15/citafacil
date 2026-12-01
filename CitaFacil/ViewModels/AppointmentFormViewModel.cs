using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CitaFacil.ViewModels;

public class AppointmentFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona un cliente")]
    [Display(Name = "Cliente")]
    public int? CustomerId { get; set; }

    [Required(ErrorMessage = "Selecciona un servicio")]
    [Display(Name = "Servicio")]
    public int? ServiceId { get; set; }

    [Required(ErrorMessage = "Indica la fecha y la hora")]
    [Display(Name = "Fecha y hora")]
    public DateTime? StartTime { get; set; }

    [MaxLength(300, ErrorMessage = "Máximo 300 caracteres")]
    [Display(Name = "Notas")]
    public string? Notes { get; set; }

    public List<SelectListItem> CustomerOptions { get; set; } = new();
    public List<SelectListItem> ServiceOptions { get; set; } = new();
}
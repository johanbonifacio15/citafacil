using System.ComponentModel.DataAnnotations;
using CitaFacil.Validation;

namespace CitaFacil.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [Display(Name = "Nombre completo")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "El correo no es válido")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres")]
    [Display(Name = "Correo electrónico")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [PhoneNumber]
    [MaxLength(20, ErrorMessage = "Máximo 20 caracteres")]
    [Display(Name = "Teléfono")]
    public string Phone { get; set; } = string.Empty;
    public List<Appointment> Appointments { get; set; } = new();
}
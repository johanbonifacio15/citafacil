using System.ComponentModel.DataAnnotations;

namespace CitaFacil.ViewModels;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Escribe tu contraseña actual")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña actual")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la nueva contraseña")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Repite la nueva contraseña")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Las contraseñas no coinciden")]
    [Display(Name = "Repetir nueva contraseña")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
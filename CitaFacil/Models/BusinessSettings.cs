using System.ComponentModel.DataAnnotations;

namespace CitaFacil.Models;

// Configuración del negocio.
public class BusinessSettings
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del negocio es obligatorio")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [Display(Name = "Nombre del negocio")]
    public string BusinessName { get; set; } = "Mi negocio";

    [DataType(DataType.Time)]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Hora de apertura")]
    public TimeOnly OpenTime { get; set; } = new(9, 0);

    [DataType(DataType.Time)]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Hora de cierre")]
    public TimeOnly CloseTime { get; set; } = new(17, 0);
}
using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Web.Models;

public class Servicio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [DisplayFormat(DataFormatString = "₡{0:N2}")]
    public decimal Precio { get; set; }

    [Display(Name = "Duración (min)")]
    public int DuracionMinutos { get; set; }

    public bool Activo { get; set; }
}

public class ServicioFormulario
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "La descripción no puede pasar de 300 caracteres")]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, 10000000, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal? Precio { get; set; }

    [Required(ErrorMessage = "La duración es obligatoria")]
    [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos")]
    [Display(Name = "Duración (minutos)")]
    public int? DuracionMinutos { get; set; }

    public bool Activo { get; set; } = true;
}

using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Web.Models;

public class Mascota
{
    public Guid Id { get; set; }

    public Guid ClienteId { get; set; }

    [Display(Name = "Dueño")]
    public string Cliente { get; set; } = string.Empty;

    public int EspecieId { get; set; }

    public string Especie { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Raza { get; set; }

    public string Sexo { get; set; } = string.Empty;

    [Display(Name = "Fecha de nacimiento")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime? FechaNacimiento { get; set; }

    [Display(Name = "Peso (kg)")]
    public decimal? Peso { get; set; }

    public bool Activa { get; set; }
}

public class MascotaFormulario
{
    [Required(ErrorMessage = "Seleccione el dueño")]
    [Display(Name = "Dueño")]
    public Guid? ClienteId { get; set; }

    [Required(ErrorMessage = "Seleccione una especie")]
    [Display(Name = "Especie")]
    public int? EspecieId { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "La raza no puede pasar de 60 caracteres")]
    public string? Raza { get; set; }

    [Required(ErrorMessage = "El sexo es obligatorio")]
    [RegularExpression("^[MH]$", ErrorMessage = "El sexo debe ser M (macho) o H (hembra)")]
    public string Sexo { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    [Range(0.01, 500, ErrorMessage = "El peso debe estar entre 0.01 y 500 kg")]
    [Display(Name = "Peso (kg)")]
    public decimal? Peso { get; set; }

    public bool Activa { get; set; } = true;
}

public class Especie
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class HistorialMascota
{
    public Guid Id { get; set; }

    [Display(Name = "Fecha")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime FechaHora { get; set; }

    public string Servicio { get; set; } = string.Empty;

    public string Veterinario { get; set; } = string.Empty;

    public string Motivo { get; set; } = string.Empty;

    [Display(Name = "Diagnóstico")]
    public string? Diagnostico { get; set; }
}

public class MascotaDetalle
{
    public Mascota Mascota { get; set; } = new();
    public List<HistorialMascota> Historial { get; set; } = new();
}

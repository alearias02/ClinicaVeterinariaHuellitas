using System.ComponentModel.DataAnnotations;
using Veterinaria.Abstracciones.Validaciones;

namespace Veterinaria.Abstracciones.Modelos
{
    public class MascotaBase
    {
        [Required(ErrorMessage = "Seleccione un dueño")]
        [Display(Name = "Dueño")]
        public Guid ClienteId { get; set; }

        [Required(ErrorMessage = "Seleccione una especie")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una especie")]
        [Display(Name = "Especie")]
        public int EspecieId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Raza { get; set; }

        [Required(ErrorMessage = "El sexo es obligatorio")]
        [RegularExpression("^[MH]$", ErrorMessage = "El sexo debe ser M (macho) o H (hembra)")]
        public string Sexo { get; set; } = string.Empty;

        [FechaNoFutura(ErrorMessage = "La fecha de nacimiento no puede ser futura")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? FechaNacimiento { get; set; }

        [Range(0.01, 500, ErrorMessage = "El peso debe estar entre 0.01 y 500 kg")]
        [Display(Name = "Peso (kg)")]
        public decimal? Peso { get; set; }
    }

    public class MascotaRequest : MascotaBase
    {
    }

    public class MascotaActualizarRequest : MascotaBase
    {
        public bool Activa { get; set; } = true;
    }

    public class MascotaResponse : MascotaBase
    {
        public Guid Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public bool Activa { get; set; }
    }

    public class EspecieResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class HistorialResponse
    {
        public Guid Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Servicio { get; set; } = string.Empty;
        public string Veterinario { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string? Diagnostico { get; set; }
    }
}

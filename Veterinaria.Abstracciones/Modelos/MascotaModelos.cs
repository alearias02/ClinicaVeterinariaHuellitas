using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Abstracciones.Modelos
{
    public class MascotaBase
    {
        public Guid ClienteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una especie")]
        public int EspecieId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(60, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 60 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Raza { get; set; }

        [Required(ErrorMessage = "El sexo es obligatorio")]
        [RegularExpression("^[MH]$", ErrorMessage = "El sexo debe ser M (macho) o H (hembra)")]
        public string Sexo { get; set; } = string.Empty;

        public DateTime? FechaNacimiento { get; set; }

        [Range(0.01, 500, ErrorMessage = "El peso debe estar entre 0.01 y 500 kg")]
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

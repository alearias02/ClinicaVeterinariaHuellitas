using System.ComponentModel.DataAnnotations;
using Veterinaria.Abstracciones.Entidades;

namespace Veterinaria.Abstracciones.Modelos
{
    public class CitaBase
    {
        [Required(ErrorMessage = "Seleccione una mascota")]
        [Display(Name = "Mascota")]
        public Guid MascotaId { get; set; }

        [Required(ErrorMessage = "Seleccione un veterinario")]
        [Display(Name = "Veterinario")]
        public Guid VeterinarioId { get; set; }

        [Required(ErrorMessage = "Seleccione un servicio")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un servicio")]
        [Display(Name = "Servicio")]
        public int ServicioId { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Display(Name = "Fecha y hora")]
        public DateTime FechaHora { get; set; }

        [Required(ErrorMessage = "El motivo es obligatorio")]
        [StringLength(300, MinimumLength = 3, ErrorMessage = "El motivo debe tener entre 3 y 300 caracteres")]
        public string Motivo { get; set; } = string.Empty;
    }

    public class CitaRequest : CitaBase
    {
    }

    public class CitaResponse : CitaBase
    {
        public Guid Id { get; set; }
        public string Mascota { get; set; } = string.Empty;
        public Guid ClienteId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Veterinario { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string? Diagnostico { get; set; }
        public decimal Precio { get; set; }
    }

    public class AtenderRequest
    {
        [Required(ErrorMessage = "El diagnóstico es obligatorio")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "El diagnóstico debe tener entre 5 y 1000 caracteres")]
        [Display(Name = "Diagnóstico")]
        public string Diagnostico { get; set; } = string.Empty;
    }

    public class CitaFiltro
    {
        public DateTime? Fecha { get; set; }
        public EstadoCita? Estado { get; set; }
    }

    public class AgendaResponse
    {
        public Guid Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Mascota { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Servicio { get; set; } = string.Empty;
        public string Veterinario { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }

    public class IngresoServicioResponse
    {
        public string Servicio { get; set; } = string.Empty;
        public int CantidadCitas { get; set; }
        public decimal Total { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Abstracciones.Modelos
{
    public class ServicioBase
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "La descripción no puede pasar de 300 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Range(0.01, 10_000_000, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Range(5, 480, ErrorMessage = "La duración debe estar entre 5 y 480 minutos")]
        [Display(Name = "Duración (minutos)")]
        public int DuracionMinutos { get; set; }
    }

    public class ServicioRequest : ServicioBase
    {
    }

    public class ServicioActualizarRequest : ServicioBase
    {
        public bool Activo { get; set; } = true;
    }

    public class ServicioResponse : ServicioBase
    {
        public int Id { get; set; }
        public bool Activo { get; set; }
    }

    public class ServicioFiltro
    {
        public string? Buscar { get; set; }
        public string? Orden { get; set; }
    }
}

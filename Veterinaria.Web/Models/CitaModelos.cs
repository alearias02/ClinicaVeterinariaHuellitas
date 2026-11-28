using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Web.Models;

public class Cita
{
    public Guid Id { get; set; }

    public Guid MascotaId { get; set; }

    public string Mascota { get; set; } = string.Empty;

    public Guid ClienteId { get; set; }

    public string Cliente { get; set; } = string.Empty;

    public Guid VeterinarioId { get; set; }

    public string Veterinario { get; set; } = string.Empty;

    public int ServicioId { get; set; }

    public string Servicio { get; set; } = string.Empty;

    [Display(Name = "Fecha y hora")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime FechaHora { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    [Display(Name = "Diagnóstico")]
    public string? Diagnostico { get; set; }

    [DisplayFormat(DataFormatString = "₡{0:N2}")]
    public decimal Precio { get; set; }
}

public class CitaFormulario
{
    [Required(ErrorMessage = "Seleccione una mascota")]
    [Display(Name = "Mascota")]
    public Guid? MascotaId { get; set; }

    [Required(ErrorMessage = "Seleccione un veterinario")]
    [Display(Name = "Veterinario")]
    public Guid? VeterinarioId { get; set; }

    [Required(ErrorMessage = "Seleccione un servicio")]
    [Display(Name = "Servicio")]
    public int? ServicioId { get; set; }

    [Required(ErrorMessage = "La fecha y hora es obligatoria")]
    [Display(Name = "Fecha y hora")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime? FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio")]
    [StringLength(300, MinimumLength = 3, ErrorMessage = "El motivo debe tener entre 3 y 300 caracteres")]
    public string Motivo { get; set; } = string.Empty;
}

public class AtenderFormulario
{
    [Required(ErrorMessage = "El diagnóstico es obligatorio")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "El diagnóstico debe tener entre 5 y 1000 caracteres")]
    [Display(Name = "Diagnóstico")]
    public string Diagnostico { get; set; } = string.Empty;
}

public class AgendaCita
{
    public Guid Id { get; set; }

    [Display(Name = "Hora")]
    [DisplayFormat(DataFormatString = "{0:HH:mm}")]
    public DateTime FechaHora { get; set; }

    public string Mascota { get; set; } = string.Empty;

    public string Cliente { get; set; } = string.Empty;

    public string Servicio { get; set; } = string.Empty;

    public string Veterinario { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;
}

public class IngresoServicio
{
    public string Servicio { get; set; } = string.Empty;

    [Display(Name = "Citas atendidas")]
    public int CantidadCitas { get; set; }

    [DisplayFormat(DataFormatString = "₡{0:N2}")]
    public decimal Total { get; set; }
}

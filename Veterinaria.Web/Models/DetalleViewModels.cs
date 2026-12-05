using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.Models;

public class DetalleClienteViewModel
{
    public ClienteResponse Cliente { get; set; } = null!;
    public List<MascotaResponse> Mascotas { get; set; } = new();
}

public class DetalleMascotaViewModel
{
    public MascotaResponse Mascota { get; set; } = null!;
    public List<HistorialResponse> Historial { get; set; } = new();
}

public class AtenderCitaViewModel
{
    public CitaResponse Cita { get; set; } = new();
    public AtenderRequest Atencion { get; set; } = new();
}

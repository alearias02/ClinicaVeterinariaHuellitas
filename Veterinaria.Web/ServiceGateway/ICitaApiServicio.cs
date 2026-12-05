using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public interface ICitaApiServicio
{
    Task<List<CitaResponse>> ListarAsync(DateTime? fecha, string? estado);
    Task<CitaResponse?> ObtenerAsync(Guid id);
    Task<(bool exito, string mensaje)> AgregarAsync(CitaRequest cita);
    Task<(bool exito, string mensaje)> EditarAsync(Guid id, CitaRequest cita);
    Task<(bool exito, string mensaje)> AtenderAsync(Guid id, AtenderRequest atencion);
    Task<(bool exito, string mensaje)> CancelarAsync(Guid id);
    Task<List<AgendaResponse>> AgendaAsync(DateTime fecha);
    Task<List<IngresoServicioResponse>> IngresosAsync(DateTime desde, DateTime hasta);
}

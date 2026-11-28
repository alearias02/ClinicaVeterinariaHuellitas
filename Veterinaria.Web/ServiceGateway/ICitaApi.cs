using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public interface ICitaApi
{
    Task<RespuestaApi<List<Cita>>> ObtenerTodasAsync(DateTime? fecha, string? estado);
    Task<RespuestaApi<Cita>> ObtenerAsync(Guid id);
    Task<RespuestaApi<Cita>> AgregarAsync(CitaFormulario cita);
    Task<RespuestaApi> EditarAsync(Guid id, CitaFormulario cita);
    Task<RespuestaApi> AtenderAsync(Guid id, AtenderFormulario atender);
    Task<RespuestaApi> CancelarAsync(Guid id);
    Task<RespuestaApi<List<AgendaCita>>> ObtenerAgendaAsync(DateTime fecha);
    Task<RespuestaApi<List<IngresoServicio>>> ObtenerIngresosAsync(DateTime desde, DateTime hasta);
}

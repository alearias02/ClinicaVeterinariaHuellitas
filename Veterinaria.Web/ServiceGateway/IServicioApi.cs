using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public interface IServicioApi
{
    Task<RespuestaApi<List<Servicio>>> ObtenerTodosAsync();
    Task<RespuestaApi<Servicio>> ObtenerAsync(int id);
    Task<RespuestaApi<Servicio>> AgregarAsync(ServicioFormulario servicio);
    Task<RespuestaApi> EditarAsync(int id, ServicioFormulario servicio);
    Task<RespuestaApi> EliminarAsync(int id);
}

using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public interface IClienteApi
{
    Task<RespuestaApi<List<Cliente>>> ObtenerTodosAsync(string? buscar);
    Task<RespuestaApi<Cliente>> ObtenerAsync(Guid id);
    Task<RespuestaApi<Cliente>> AgregarAsync(ClienteFormulario cliente);
    Task<RespuestaApi> EditarAsync(Guid id, ClienteFormulario cliente);
    Task<RespuestaApi> EliminarAsync(Guid id);
    Task<RespuestaApi<List<Mascota>>> ObtenerMascotasAsync(Guid id);
}

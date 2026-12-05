using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public interface IServicioApiServicio
{
    Task<List<ServicioResponse>> ListarAsync(string? buscar, string? orden);
    Task<ServicioResponse?> ObtenerAsync(int id);
    Task<(bool exito, string mensaje)> AgregarAsync(ServicioRequest servicio);
    Task<(bool exito, string mensaje)> EditarAsync(int id, ServicioActualizarRequest servicio);
    Task<(bool exito, string mensaje)> EliminarAsync(int id);
}

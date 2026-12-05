using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public interface IClienteApiServicio
{
    Task<List<ClienteResponse>> ListarAsync(string? buscar);
    Task<ClienteResponse?> ObtenerAsync(Guid id);
    Task<(bool exito, string mensaje)> AgregarAsync(ClienteRequest cliente);
    Task<(bool exito, string mensaje)> EditarAsync(Guid id, ClienteActualizarRequest cliente);
    Task<(bool exito, string mensaje)> EliminarAsync(Guid id);
}

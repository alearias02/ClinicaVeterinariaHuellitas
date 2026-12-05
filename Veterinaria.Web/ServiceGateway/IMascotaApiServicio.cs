using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public interface IMascotaApiServicio
{
    Task<List<MascotaResponse>> ListarAsync(Guid? clienteId);
    Task<MascotaResponse?> ObtenerAsync(Guid id);
    Task<(bool exito, string mensaje)> AgregarAsync(MascotaRequest mascota);
    Task<(bool exito, string mensaje)> EditarAsync(Guid id, MascotaActualizarRequest mascota);
    Task<(bool exito, string mensaje)> EliminarAsync(Guid id);
    Task<List<HistorialResponse>> HistorialAsync(Guid id);
    Task<List<EspecieResponse>> EspeciesAsync();
}

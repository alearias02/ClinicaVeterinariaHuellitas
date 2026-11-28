using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public interface IMascotaApi
{
    Task<RespuestaApi<List<Mascota>>> ObtenerTodasAsync(Guid? clienteId);
    Task<RespuestaApi<Mascota>> ObtenerAsync(Guid id);
    Task<RespuestaApi<Mascota>> AgregarAsync(MascotaFormulario mascota);
    Task<RespuestaApi> EditarAsync(Guid id, MascotaFormulario mascota);
    Task<RespuestaApi> EliminarAsync(Guid id);
    Task<RespuestaApi<List<HistorialMascota>>> ObtenerHistorialAsync(Guid id);
    Task<RespuestaApi<List<Especie>>> ObtenerEspeciesAsync();
}

using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public interface IUsuarioApi
{
    Task<RespuestaApi<UsuarioSesion>> LoginAsync(LoginFormulario login);
    Task<RespuestaApi<List<Usuario>>> ObtenerTodosAsync();
    Task<RespuestaApi<Usuario>> ObtenerAsync(Guid id);
    Task<RespuestaApi<Usuario>> AgregarAsync(UsuarioFormulario usuario);
    Task<RespuestaApi> EditarAsync(Guid id, UsuarioEditarFormulario usuario);
    Task<RespuestaApi<List<Usuario>>> ObtenerVeterinariosAsync();
    Task<RespuestaApi<List<Rol>>> ObtenerRolesAsync();
}

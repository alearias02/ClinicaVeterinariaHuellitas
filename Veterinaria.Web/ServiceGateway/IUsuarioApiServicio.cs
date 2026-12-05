using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public interface IUsuarioApiServicio
{
    Task<List<UsuarioResponse>> ListarAsync();
    Task<UsuarioResponse?> ObtenerAsync(Guid id);
    Task<(bool exito, string mensaje)> AgregarAsync(UsuarioRequest usuario);
    Task<(bool exito, string mensaje)> EditarAsync(Guid id, UsuarioActualizarRequest usuario);
    Task<LoginResponse?> LoginAsync(LoginRequest login);
    Task<List<UsuarioResponse>> VeterinariosAsync();
    Task<List<RolResponse>> RolesAsync();
}

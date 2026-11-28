using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public class UsuarioApi : ApiServicioBase, IUsuarioApi
{
    public UsuarioApi(HttpClient clienteHttp) : base(clienteHttp)
    {
    }

    public async Task<RespuestaApi<UsuarioSesion>> LoginAsync(LoginFormulario login)
    {
        return await PostAsync<UsuarioSesion>("api/Usuarios/login", login);
    }

    public async Task<RespuestaApi<List<Usuario>>> ObtenerTodosAsync()
    {
        return await GetAsync<List<Usuario>>("api/Usuarios");
    }

    public async Task<RespuestaApi<Usuario>> ObtenerAsync(Guid id)
    {
        return await GetAsync<Usuario>($"api/Usuarios/{id}");
    }

    public async Task<RespuestaApi<Usuario>> AgregarAsync(UsuarioFormulario usuario)
    {
        return await PostAsync<Usuario>("api/Usuarios", usuario);
    }

    public async Task<RespuestaApi> EditarAsync(Guid id, UsuarioEditarFormulario usuario)
    {
        return await PutAsync($"api/Usuarios/{id}", usuario);
    }

    public async Task<RespuestaApi<List<Usuario>>> ObtenerVeterinariosAsync()
    {
        return await GetAsync<List<Usuario>>("api/Usuarios/veterinarios");
    }

    public async Task<RespuestaApi<List<Rol>>> ObtenerRolesAsync()
    {
        return await GetAsync<List<Rol>>("api/Roles");
    }
}

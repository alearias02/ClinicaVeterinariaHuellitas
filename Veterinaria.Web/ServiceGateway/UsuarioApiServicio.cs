using System.Net;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public class UsuarioApiServicio : IUsuarioApiServicio
{
    private readonly HttpClient _httpClient;

    public UsuarioApiServicio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<UsuarioResponse>> ListarAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<UsuarioResponse>>("api/Usuario") ?? new();
    }

    public async Task<UsuarioResponse?> ObtenerAsync(Guid id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Usuario/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<UsuarioResponse>();
    }

    public async Task<(bool exito, string mensaje)> AgregarAsync(UsuarioRequest usuario)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Usuario", usuario);
        return await RespuestaApi.LeerAsync(respuesta, "Usuario registrado correctamente");
    }

    public async Task<(bool exito, string mensaje)> EditarAsync(Guid id, UsuarioActualizarRequest usuario)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Usuario/{id}", usuario);
        return await RespuestaApi.LeerAsync(respuesta, "Usuario actualizado correctamente");
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest login)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Usuario/login", login);
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<LoginResponse>();
    }

    public async Task<List<UsuarioResponse>> VeterinariosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<UsuarioResponse>>("api/Usuario/veterinarios") ?? new();
    }

    public async Task<List<RolResponse>> RolesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<RolResponse>>("api/Rol") ?? new();
    }
}

using System.Net;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public class ServicioApiServicio : IServicioApiServicio
{
    private readonly HttpClient _httpClient;

    public ServicioApiServicio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ServicioResponse>> ListarAsync(string? buscar, string? orden)
    {
        return await _httpClient.GetFromJsonAsync<List<ServicioResponse>>($"api/Servicio?buscar={Uri.EscapeDataString(buscar ?? string.Empty)}&orden={orden}") ?? new();
    }

    public async Task<ServicioResponse?> ObtenerAsync(int id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Servicio/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<ServicioResponse>();
    }

    public async Task<(bool exito, string mensaje)> AgregarAsync(ServicioRequest servicio)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Servicio", servicio);
        return await RespuestaApi.LeerAsync(respuesta, "Servicio registrado correctamente");
    }

    public async Task<(bool exito, string mensaje)> EditarAsync(int id, ServicioActualizarRequest servicio)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Servicio/{id}", servicio);
        return await RespuestaApi.LeerAsync(respuesta, "Servicio actualizado correctamente");
    }

    public async Task<(bool exito, string mensaje)> EliminarAsync(int id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Servicio/{id}");
        return await RespuestaApi.LeerAsync(respuesta, "Servicio eliminado correctamente");
    }
}

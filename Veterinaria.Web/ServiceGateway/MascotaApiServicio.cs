using System.Net;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public class MascotaApiServicio : IMascotaApiServicio
{
    private readonly HttpClient _httpClient;

    public MascotaApiServicio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MascotaResponse>> ListarAsync(Guid? clienteId)
    {
        return await _httpClient.GetFromJsonAsync<List<MascotaResponse>>($"api/Mascota?clienteId={clienteId}") ?? new();
    }

    public async Task<MascotaResponse?> ObtenerAsync(Guid id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Mascota/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<MascotaResponse>();
    }

    public async Task<(bool exito, string mensaje)> AgregarAsync(MascotaRequest mascota)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Mascota", mascota);
        return await RespuestaApi.LeerAsync(respuesta, "Mascota registrada correctamente");
    }

    public async Task<(bool exito, string mensaje)> EditarAsync(Guid id, MascotaActualizarRequest mascota)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Mascota/{id}", mascota);
        return await RespuestaApi.LeerAsync(respuesta, "Mascota actualizada correctamente");
    }

    public async Task<(bool exito, string mensaje)> EliminarAsync(Guid id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Mascota/{id}");
        return await RespuestaApi.LeerAsync(respuesta, "Mascota eliminada correctamente");
    }

    public async Task<List<HistorialResponse>> HistorialAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<List<HistorialResponse>>($"api/Mascota/{id}/historial") ?? new();
    }

    public async Task<List<EspecieResponse>> EspeciesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<EspecieResponse>>("api/Especie") ?? new();
    }
}

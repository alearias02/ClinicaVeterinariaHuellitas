using System.Net;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public class ClienteApiServicio : IClienteApiServicio
{
    private readonly HttpClient _httpClient;

    public ClienteApiServicio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ClienteResponse>> ListarAsync(string? buscar)
    {
        return await _httpClient.GetFromJsonAsync<List<ClienteResponse>>($"api/Cliente?buscar={Uri.EscapeDataString(buscar ?? string.Empty)}") ?? new();
    }

    public async Task<ClienteResponse?> ObtenerAsync(Guid id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Cliente/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<ClienteResponse>();
    }

    public async Task<(bool exito, string mensaje)> AgregarAsync(ClienteRequest cliente)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Cliente", cliente);
        return await RespuestaApi.LeerAsync(respuesta, "Cliente registrado correctamente");
    }

    public async Task<(bool exito, string mensaje)> EditarAsync(Guid id, ClienteActualizarRequest cliente)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Cliente/{id}", cliente);
        return await RespuestaApi.LeerAsync(respuesta, "Cliente actualizado correctamente");
    }

    public async Task<(bool exito, string mensaje)> EliminarAsync(Guid id)
    {
        var respuesta = await _httpClient.DeleteAsync($"api/Cliente/{id}");
        return await RespuestaApi.LeerAsync(respuesta, "Cliente eliminado correctamente");
    }
}

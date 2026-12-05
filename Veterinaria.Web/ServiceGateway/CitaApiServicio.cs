using System.Net;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.Web.ServiceGateway;

public class CitaApiServicio : ICitaApiServicio
{
    private readonly HttpClient _httpClient;

    public CitaApiServicio(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CitaResponse>> ListarAsync(DateTime? fecha, string? estado)
    {
        return await _httpClient.GetFromJsonAsync<List<CitaResponse>>($"api/Cita?fecha={fecha:yyyy-MM-dd}&estado={estado}") ?? new();
    }

    public async Task<CitaResponse?> ObtenerAsync(Guid id)
    {
        var respuesta = await _httpClient.GetAsync($"api/Cita/{id}");
        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            return null;

        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<CitaResponse>();
    }

    public async Task<(bool exito, string mensaje)> AgregarAsync(CitaRequest cita)
    {
        var respuesta = await _httpClient.PostAsJsonAsync("api/Cita", cita);
        return await RespuestaApi.LeerAsync(respuesta, "Cita programada correctamente");
    }

    public async Task<(bool exito, string mensaje)> EditarAsync(Guid id, CitaRequest cita)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Cita/{id}", cita);
        return await RespuestaApi.LeerAsync(respuesta, "Cita actualizada correctamente");
    }

    public async Task<(bool exito, string mensaje)> AtenderAsync(Guid id, AtenderRequest atencion)
    {
        var respuesta = await _httpClient.PutAsJsonAsync($"api/Cita/{id}/atender", atencion);
        return await RespuestaApi.LeerAsync(respuesta, "La cita se marcó como atendida");
    }

    public async Task<(bool exito, string mensaje)> CancelarAsync(Guid id)
    {
        var respuesta = await _httpClient.PutAsync($"api/Cita/{id}/cancelar", null);
        return await RespuestaApi.LeerAsync(respuesta, "Cita cancelada correctamente");
    }

    public async Task<List<AgendaResponse>> AgendaAsync(DateTime fecha)
    {
        return await _httpClient.GetFromJsonAsync<List<AgendaResponse>>($"api/Cita/agenda?fecha={fecha:yyyy-MM-dd}") ?? new();
    }

    public async Task<List<IngresoServicioResponse>> IngresosAsync(DateTime desde, DateTime hasta)
    {
        return await _httpClient.GetFromJsonAsync<List<IngresoServicioResponse>>($"api/Cita/ingresos?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}") ?? new();
    }
}

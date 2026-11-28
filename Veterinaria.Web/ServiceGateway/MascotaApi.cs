using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public class MascotaApi : ApiServicioBase, IMascotaApi
{
    public MascotaApi(HttpClient clienteHttp) : base(clienteHttp)
    {
    }

    public async Task<RespuestaApi<List<Mascota>>> ObtenerTodasAsync(Guid? clienteId)
    {
        var url = "api/Mascotas";
        if (clienteId.HasValue)
            url += $"?clienteId={clienteId.Value}";

        return await GetAsync<List<Mascota>>(url);
    }

    public async Task<RespuestaApi<Mascota>> ObtenerAsync(Guid id)
    {
        return await GetAsync<Mascota>($"api/Mascotas/{id}");
    }

    public async Task<RespuestaApi<Mascota>> AgregarAsync(MascotaFormulario mascota)
    {
        return await PostAsync<Mascota>("api/Mascotas", mascota);
    }

    public async Task<RespuestaApi> EditarAsync(Guid id, MascotaFormulario mascota)
    {
        return await PutAsync($"api/Mascotas/{id}", mascota);
    }

    public async Task<RespuestaApi> EliminarAsync(Guid id)
    {
        return await DeleteAsync($"api/Mascotas/{id}");
    }

    public async Task<RespuestaApi<List<HistorialMascota>>> ObtenerHistorialAsync(Guid id)
    {
        return await GetAsync<List<HistorialMascota>>($"api/Mascotas/{id}/historial");
    }

    public async Task<RespuestaApi<List<Especie>>> ObtenerEspeciesAsync()
    {
        return await GetAsync<List<Especie>>("api/Especies");
    }
}

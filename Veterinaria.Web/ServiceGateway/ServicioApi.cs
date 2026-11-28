using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public class ServicioApi : ApiServicioBase, IServicioApi
{
    public ServicioApi(HttpClient clienteHttp) : base(clienteHttp)
    {
    }

    public async Task<RespuestaApi<List<Servicio>>> ObtenerTodosAsync()
    {
        return await GetAsync<List<Servicio>>("api/Servicios");
    }

    public async Task<RespuestaApi<Servicio>> ObtenerAsync(int id)
    {
        return await GetAsync<Servicio>($"api/Servicios/{id}");
    }

    public async Task<RespuestaApi<Servicio>> AgregarAsync(ServicioFormulario servicio)
    {
        return await PostAsync<Servicio>("api/Servicios", servicio);
    }

    public async Task<RespuestaApi> EditarAsync(int id, ServicioFormulario servicio)
    {
        return await PutAsync($"api/Servicios/{id}", servicio);
    }

    public async Task<RespuestaApi> EliminarAsync(int id)
    {
        return await DeleteAsync($"api/Servicios/{id}");
    }
}

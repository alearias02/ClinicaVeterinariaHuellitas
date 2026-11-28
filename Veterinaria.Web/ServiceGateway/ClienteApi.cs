using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public class ClienteApi : ApiServicioBase, IClienteApi
{
    public ClienteApi(HttpClient clienteHttp) : base(clienteHttp)
    {
    }

    public async Task<RespuestaApi<List<Cliente>>> ObtenerTodosAsync(string? buscar)
    {
        var url = "api/Clientes";
        if (!string.IsNullOrWhiteSpace(buscar))
            url += $"?buscar={Uri.EscapeDataString(buscar.Trim())}";

        return await GetAsync<List<Cliente>>(url);
    }

    public async Task<RespuestaApi<Cliente>> ObtenerAsync(Guid id)
    {
        return await GetAsync<Cliente>($"api/Clientes/{id}");
    }

    public async Task<RespuestaApi<Cliente>> AgregarAsync(ClienteFormulario cliente)
    {
        return await PostAsync<Cliente>("api/Clientes", cliente);
    }

    public async Task<RespuestaApi> EditarAsync(Guid id, ClienteFormulario cliente)
    {
        return await PutAsync($"api/Clientes/{id}", cliente);
    }

    public async Task<RespuestaApi> EliminarAsync(Guid id)
    {
        return await DeleteAsync($"api/Clientes/{id}");
    }

    public async Task<RespuestaApi<List<Mascota>>> ObtenerMascotasAsync(Guid id)
    {
        return await GetAsync<List<Mascota>>($"api/Clientes/{id}/mascotas");
    }
}

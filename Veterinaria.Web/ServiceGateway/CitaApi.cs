using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public class CitaApi : ApiServicioBase, ICitaApi
{
    public CitaApi(HttpClient clienteHttp) : base(clienteHttp)
    {
    }

    public async Task<RespuestaApi<List<Cita>>> ObtenerTodasAsync(DateTime? fecha, string? estado)
    {
        var filtros = new List<string>();
        if (fecha.HasValue)
            filtros.Add($"fecha={fecha.Value:yyyy-MM-dd}");
        if (!string.IsNullOrEmpty(estado))
            filtros.Add($"estado={estado}");

        var url = "api/Citas";
        if (filtros.Count > 0)
            url += "?" + string.Join("&", filtros);

        return await GetAsync<List<Cita>>(url);
    }

    public async Task<RespuestaApi<Cita>> ObtenerAsync(Guid id)
    {
        return await GetAsync<Cita>($"api/Citas/{id}");
    }

    public async Task<RespuestaApi<Cita>> AgregarAsync(CitaFormulario cita)
    {
        return await PostAsync<Cita>("api/Citas", cita);
    }

    public async Task<RespuestaApi> EditarAsync(Guid id, CitaFormulario cita)
    {
        return await PutAsync($"api/Citas/{id}", cita);
    }

    public async Task<RespuestaApi> AtenderAsync(Guid id, AtenderFormulario atender)
    {
        return await PutAsync($"api/Citas/{id}/atender", atender);
    }

    public async Task<RespuestaApi> CancelarAsync(Guid id)
    {
        return await PutAsync($"api/Citas/{id}/cancelar", null);
    }

    public async Task<RespuestaApi<List<AgendaCita>>> ObtenerAgendaAsync(DateTime fecha)
    {
        return await GetAsync<List<AgendaCita>>($"api/Citas/agenda?fecha={fecha:yyyy-MM-dd}");
    }

    public async Task<RespuestaApi<List<IngresoServicio>>> ObtenerIngresosAsync(DateTime desde, DateTime hasta)
    {
        return await GetAsync<List<IngresoServicio>>($"api/Citas/ingresos?desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}");
    }
}

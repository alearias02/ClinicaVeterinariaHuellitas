namespace Veterinaria.Web.ServiceGateway;

public static class RespuestaApi
{
    public static async Task<(bool exito, string mensaje)> LeerAsync(HttpResponseMessage respuesta, string mensajeExito)
    {
        if (respuesta.IsSuccessStatusCode)
            return (true, mensajeExito);

        var error = await respuesta.Content.ReadFromJsonAsync<ErrorApi>();
        return (false, error?.Mensaje ?? "La API no pudo completar la operación");
    }
}

public record ErrorApi(string? Mensaje);

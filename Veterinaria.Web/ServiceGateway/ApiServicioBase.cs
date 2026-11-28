using Veterinaria.Web.Models;

namespace Veterinaria.Web.ServiceGateway;

public abstract class ApiServicioBase
{
    private const string MensajeSinConexion = "No se pudo conectar con la API de la veterinaria. Verifique que el proyecto Veterinaria.API esté en ejecución.";

    protected readonly HttpClient _clienteHttp;

    protected ApiServicioBase(HttpClient clienteHttp)
    {
        _clienteHttp = clienteHttp;
    }

    protected async Task<RespuestaApi<T>> GetAsync<T>(string url)
    {
        try
        {
            var respuestaHttp = await _clienteHttp.GetAsync(url);
            return await LeerRespuesta<T>(respuestaHttp);
        }
        catch (HttpRequestException)
        {
            return new RespuestaApi<T> { Exito = false, Mensaje = MensajeSinConexion };
        }
        catch (TaskCanceledException)
        {
            return new RespuestaApi<T> { Exito = false, Mensaje = MensajeSinConexion };
        }
    }

    protected async Task<RespuestaApi<T>> PostAsync<T>(string url, object datos)
    {
        try
        {
            var respuestaHttp = await _clienteHttp.PostAsJsonAsync(url, datos);
            return await LeerRespuesta<T>(respuestaHttp);
        }
        catch (HttpRequestException)
        {
            return new RespuestaApi<T> { Exito = false, Mensaje = MensajeSinConexion };
        }
        catch (TaskCanceledException)
        {
            return new RespuestaApi<T> { Exito = false, Mensaje = MensajeSinConexion };
        }
    }

    protected async Task<RespuestaApi> PutAsync(string url, object? datos)
    {
        try
        {
            var respuestaHttp = datos == null
                ? await _clienteHttp.PutAsync(url, null)
                : await _clienteHttp.PutAsJsonAsync(url, datos);
            return await LeerRespuesta(respuestaHttp);
        }
        catch (HttpRequestException)
        {
            return new RespuestaApi { Exito = false, Mensaje = MensajeSinConexion };
        }
        catch (TaskCanceledException)
        {
            return new RespuestaApi { Exito = false, Mensaje = MensajeSinConexion };
        }
    }

    protected async Task<RespuestaApi> DeleteAsync(string url)
    {
        try
        {
            var respuestaHttp = await _clienteHttp.DeleteAsync(url);
            return await LeerRespuesta(respuestaHttp);
        }
        catch (HttpRequestException)
        {
            return new RespuestaApi { Exito = false, Mensaje = MensajeSinConexion };
        }
        catch (TaskCanceledException)
        {
            return new RespuestaApi { Exito = false, Mensaje = MensajeSinConexion };
        }
    }

    private static async Task<RespuestaApi<T>> LeerRespuesta<T>(HttpResponseMessage respuestaHttp)
    {
        if (!respuestaHttp.IsSuccessStatusCode)
            return new RespuestaApi<T> { Exito = false, Mensaje = await LeerError(respuestaHttp) };

        var datos = await respuestaHttp.Content.ReadFromJsonAsync<T>();
        return new RespuestaApi<T> { Exito = true, Datos = datos };
    }

    private static async Task<RespuestaApi> LeerRespuesta(HttpResponseMessage respuestaHttp)
    {
        if (!respuestaHttp.IsSuccessStatusCode)
            return new RespuestaApi { Exito = false, Mensaje = await LeerError(respuestaHttp) };

        return new RespuestaApi { Exito = true };
    }

    private static async Task<string> LeerError(HttpResponseMessage respuestaHttp)
    {
        var tipoContenido = respuestaHttp.Content.Headers.ContentType?.MediaType ?? string.Empty;
        if (tipoContenido.Contains("json"))
        {
            var error = await respuestaHttp.Content.ReadFromJsonAsync<ErrorApi>();

            if (!string.IsNullOrEmpty(error?.Mensaje))
                return error.Mensaje;

            if (error?.Errors != null && error.Errors.Count > 0)
                return string.Join(" ", error.Errors.SelectMany(x => x.Value));
        }

        return $"La API respondió con un error ({(int)respuestaHttp.StatusCode} {respuestaHttp.ReasonPhrase})";
    }
}

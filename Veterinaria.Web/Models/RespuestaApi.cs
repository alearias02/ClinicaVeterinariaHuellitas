namespace Veterinaria.Web.Models;

public class RespuestaApi
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}

public class RespuestaApi<T> : RespuestaApi
{
    public T? Datos { get; set; }
}

public class ErrorApi
{
    public string? Mensaje { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}

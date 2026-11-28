namespace Veterinaria.Abstracciones.Modelos
{
    public enum TipoError
    {
        Ninguno,
        Validacion,
        NoEncontrado,
        Conflicto,
        NoAutorizado
    }

    public class Resultado
    {
        public bool Exito { get; protected set; }
        public string Mensaje { get; protected set; } = string.Empty;
        public TipoError Error { get; protected set; }

        public static Resultado Exitoso(string mensaje = "") =>
            new() { Exito = true, Mensaje = mensaje };

        public static Resultado Fallido(TipoError tipoError, string mensaje) =>
            new() { Exito = false, Error = tipoError, Mensaje = mensaje };
    }

    public class Resultado<T> : Resultado
    {
        public T? Datos { get; private set; }

        public static Resultado<T> Exitoso(T datos, string mensaje = "") =>
            new() { Exito = true, Datos = datos, Mensaje = mensaje };

        public static new Resultado<T> Fallido(TipoError tipoError, string mensaje) =>
            new() { Exito = false, Error = tipoError, Mensaje = mensaje };
    }
}

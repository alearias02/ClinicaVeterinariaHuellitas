namespace Veterinaria.Abstracciones.Excepciones
{
    public class FechaInvalidaException : Exception
    {
        public DateTime Fecha { get; }

        public FechaInvalidaException(DateTime fecha)
            : base($"La fecha {fecha:dd/MM/yyyy HH:mm} no es válida: la cita debe ser futura")
        {
            Fecha = fecha;
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Abstracciones.Validaciones
{
    public class FechaNoFuturaAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is DateTime fecha)
                return fecha.Date <= DateTime.Today;

            return true;
        }
    }
}

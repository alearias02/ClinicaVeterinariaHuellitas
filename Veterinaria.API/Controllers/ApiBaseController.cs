using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [ApiController]
    [Produces("application/json")]
    public abstract class ApiBaseController : ControllerBase
    {
        protected IActionResult Responder(Resultado resultado)
        {
            if (!resultado.Exito)
                return Error(resultado);

            return NoContent();
        }

        protected IActionResult Responder<T>(Resultado<T> resultado)
        {
            if (!resultado.Exito)
                return Error(resultado);

            return Ok(resultado.Datos);
        }

        protected IActionResult Error(Resultado resultado)
        {
            var respuestaError = new { mensaje = resultado.Mensaje };

            return resultado.Error switch
            {
                TipoError.NoEncontrado => NotFound(respuestaError),
                TipoError.Conflicto => Conflict(respuestaError),
                TipoError.NoAutorizado => Unauthorized(respuestaError),
                _ => BadRequest(respuestaError)
            };
        }
    }
}

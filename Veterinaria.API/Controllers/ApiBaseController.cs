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
            return resultado.Exito ? NoContent() : Error(resultado);
        }

        protected IActionResult Responder<T>(Resultado<T> resultado)
        {
            return resultado.Exito ? Ok(resultado.Datos) : Error(resultado);
        }

        protected IActionResult Error(Resultado resultado)
        {
            var cuerpo = new { mensaje = resultado.Mensaje };

            return resultado.Error switch
            {
                TipoError.NoEncontrado => NotFound(cuerpo),
                TipoError.Conflicto => Conflict(cuerpo),
                TipoError.NoAutorizado => Unauthorized(cuerpo),
                _ => BadRequest(cuerpo)
            };
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class RolController : ApiBaseController, IRolController
    {
        private readonly IUsuarioFlujo _usuarioFlujo;

        public RolController(IUsuarioFlujo usuarioFlujo)
        {
            _usuarioFlujo = usuarioFlujo;
        }

        // GET api/Rol
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            return Ok(await _usuarioFlujo.ObtenerRoles());
        }
    }
}

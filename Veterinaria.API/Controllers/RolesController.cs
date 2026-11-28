using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class RolesController : ApiBaseController, IRolesController
    {
        private readonly IUsuarioFlujo _usuarioFlujo;

        public RolesController(IUsuarioFlujo usuarioFlujo)
        {
            _usuarioFlujo = usuarioFlujo;
        }

        // GET: api/Roles
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            var roles = await _usuarioFlujo.ObtenerRoles();
            return Ok(roles);
        }
    }
}

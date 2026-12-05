using Microsoft.AspNetCore.Mvc;
using Veterinaria.Abstracciones.Interfaces.API;
using Veterinaria.Abstracciones.Interfaces.Flujo;
using Veterinaria.Abstracciones.Modelos;

namespace Veterinaria.API.Controllers
{
    [Route("api/[controller]")]
    public class UsuarioController : ApiBaseController, IUsuarioController
    {
        private readonly IUsuarioFlujo _usuarioFlujo;

        public UsuarioController(IUsuarioFlujo usuarioFlujo)
        {
            _usuarioFlujo = usuarioFlujo;
        }

        // POST api/Usuario/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            return Responder(await _usuarioFlujo.Login(login));
        }

        // GET api/Usuario
        [HttpGet]
        public async Task<IActionResult> Obtener()
        {
            return Ok(await _usuarioFlujo.Obtener());
        }

        // GET api/Usuario/{Id}
        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> Obtener([FromRoute] Guid Id)
        {
            return Responder(await _usuarioFlujo.Obtener(Id));
        }

        // POST api/Usuario
        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] UsuarioRequest usuario)
        {
            var resultado = await _usuarioFlujo.Agregar(usuario);
            if (!resultado.Exito)
                return Error(resultado);

            return CreatedAtAction(nameof(Obtener), new { Id = resultado.Datos!.Id }, resultado.Datos);
        }

        // PUT api/Usuario/{Id}
        [HttpPut("{Id:guid}")]
        public async Task<IActionResult> Editar([FromRoute] Guid Id, [FromBody] UsuarioActualizarRequest usuario)
        {
            return Responder(await _usuarioFlujo.Editar(Id, usuario));
        }

        // GET api/Usuario/veterinarios
        [HttpGet("veterinarios")]
        public async Task<IActionResult> Veterinarios()
        {
            return Ok(await _usuarioFlujo.ObtenerVeterinarios());
        }
    }
}
